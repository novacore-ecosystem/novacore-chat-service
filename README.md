# novacore-chat-service

Real-time messaging of NovaCore: direct and group chat between users, and customer support with guests, queues, ownership transfer and history.

## Place in NovaCore
**Serves:** `nova-cs` (customer support agents: queue, ownership, transfer, history), the visitor chat widget (`nova-landing` and customer sites), and staff chat inside apps.
**Also owns:** inbound social channels (Zalo Official Account now, Facebook Messenger later): customers who write to a tenant account become contacts and their messages join the support queue; staff replies go back through the channel.
**Does not own:** support email, notification delivery (notification service), AI answers (AI service), user accounts (account service).
**Used by:** `nova-cs`, `nova-landing`, `nova-wcm` during the transition.

## Run locally

Needs the .NET 10 SDK, PostgreSQL, MongoDB and Kafka, and access to the `github-nova` package feed.

```bash
dotnet run --project src/NovaCore.Chat.DbMigrator
dotnet run --project src/NovaCore.Chat.API
dotnet test
```

Multi-tenancy is off by default: everything lives in the host database.

## Callers

| Caller | Token | Can use |
|---|---|---|
| User | Access token of the identity service | Direct and group chat; support as a customer, or as staff with permissions |
| Guest | From `POST /guest-sessions`, valid 7 days, accepted by this service only | Own support conversations |
| Service | Access token with `chat-service:system-messages:send` | Notices into conversations |

## Routes

| Route | Use |
|---|---|
| `/conversations` | Direct and group chat, messages, pins, read marks |
| `/messages` | Recall, react, hide, sync after reconnect |
| `/guest-sessions` | Guest identity |
| `/support` | Support conversations, transfers, notes, tags, rating |
| `/contacts`, `/queues`, `/tags`, `/reason-suggestions` | Support setup |
| `/admin/channels` | Channel accounts (Zalo): connect, rotate credentials, token state |
| `/webhooks/zalo/{tenant}` | Zalo events, anonymous, checked by signature |
| `/deadletters` | Events that kept failing |

## Live events

Connect to the SignalR hub `/hubs/chat` with the token (`access_token` query in browsers). The hub only pushes; every change goes through the REST API.

`message.received`, `message.changed`, `message.hidden`, `receipt.updated`, `conversation.changed`, `transfer.changed`, `queue.changed`

## Migrations

```bash
dotnet ef migrations add <Name> \
  --project src/NovaCore.Chat.Persistence \
  --startup-project src/NovaCore.Chat.Persistence
```

## Deploy

See [deploy/k8s/README.md](deploy/k8s/README.md).

## Tasks
Open and done work is tracked in `Tasks/README.md`.

## Channels (Zalo)
- One Zalo app per tenant. The account keeps app id, secret key, access token and refresh token; the secrets are stored encrypted with a key ring from the vault (`Encryption:ActiveKeyId` and `Encryption:Keys:<id>`, the service refuses to start without it).
- Access tokens are renewed automatically before they expire (refresh tokens are single use); when Zalo refuses a renewal the account shows `needsReauthorization`.
- Every webhook and every Zalo API request and answer is logged raw with tokens masked, so real behavior can be compared with the Zalo docs.
- Handled customer events: text message, delivered, seen. Other events are logged and dropped.
- Test and deploy steps: `local-docs/workflow/zalo-test-runbook.md`; a signed webhook can be sent with `scripts/send-zalo-webhook.ps1`.
