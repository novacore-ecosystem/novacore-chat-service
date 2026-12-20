# 2026-12-001 Support module: contact forms, requests and analytics
- Status: open
- Created: 2026-12-20
- Done: -
- Commit: -
- Needs confirmation: Contract comes from the nova-cs and nova-wcm mockups. Split into its own service only when mail threads and tickets land and load or ownership asks for it.

## Goal
Add a `support` module inside this service (own folders, own tables, own endpoints under `/support/...`, no shared types with realtime chat) that stores:
- Form definitions, versioned: fields (key, label, type, required), whether a reply is required, designed in nova-wcm (Integrations > Forms).
- Submissions: dynamic answers validated against the form version, `formId` + `formVersion`, source page, contact.
- Per submission state: `seenAt/seenBy`, `replyState` (NotRequired, Pending, Replied), assignee, status (New, Assigned, Replied, Closed), reply text, mail reference.
- Routing and opening hours settings, response analytics (chat and forms).

## Public intake
`POST /public/support/contact-requests` through the gateway, no login. Tenant by client key, origin checked against the tenant allowed origins. Rate limit, honeypot field, size limit.

## Events
Publish `ContactRequestCreated`, `ContactRequestReplied`. Consume `MailReceived` from the notification service and match it by reference to a submission (sets `replyState`, seen state resets to unseen).

## Where
Support module (Domain, Application, Persistence tables, API endpoints). PostgreSQL per tenant like the rest.

## Reuse check
To check before coding: Contact (guest identity), support queues and assignment for routing, outbox for events.

## Notes
Backend follows the frontend contract. Do not start before the mockups are reviewed. Mail transport is the notification service (task 2026-12-001 there).
