# Kubernetes deployment

Kustomize manifests for the API and the database migrator. PostgreSQL, Kafka, MongoDB, Vault and an NGINX ingress controller must already exist. Needs Kubernetes 1.30 or later.

```
base/api          Deployment, Service, NetworkPolicy
base/migrator     Job that migrates, adds the default support queue and publishes permissions
overlays/<env>/   vault (where secrets are), api, migrator
```

## Before the first deployment

1. Publish the building block versions listed in `Directory.Packages.props` to the package feed.
2. Replace the example hosts, Vault address and image names in `overlays/<env>`.
3. Build and push both images with an immutable tag.

## Vault secrets

Path `secret/novacore/<env>/chat-service` (KV v2). Keys use `__` for nesting. A Vault value overrides an environment variable of the same name.

Every `{{name}}` value of `appsettings.json` must be supplied, otherwise startup stops and lists the missing keys. Empty values belong to optional features and are only needed once the feature is on.

| Key | Value |
|---|---|
| `ConnectionStrings__DefaultConnection` | PostgreSQL of the host |
| `Mongo__ConnectionString` | Inbox, outbox and jobs |
| `Kafka__BootstrapServers` | Brokers |
| `Jwt__SecretKey`, `Jwt__Issuer`, `Jwt__Audience` | Access tokens (key of 32+ characters) |
| `GuestToken__SecretKey`, `GuestToken__Issuer`, `GuestToken__Audience` | Guest tokens; key and audience must differ from the `Jwt` ones |
| `Realtime__RedisConnectionString` | Redis that shares live events between instances; required with more than one replica |
| `Logging__Seq__Url`, `Tracing__Endpoint` | Log and trace collectors |
| `MultiTenancy__Enabled`, `MultiTenancy__TenantServiceAddress`, `MultiTenancy__ServiceKey` | A database per tenant, read from the tenant service |
| `Encryption__DistributionKey` | Same value as the tenant service; needed with multi-tenancy |
| `Cache__ConnectionString` | Optional Redis cache of tenant configuration |

## Deploy

Once per environment (the namespace and the Vault token are never committed):

```bash
kubectl create namespace nova-dev
kubectl -n nova-dev create secret generic chat-service-vault-token --from-literal=token="$VAULT_TOKEN"
kubectl -n nova-dev create secret tls chat-service-tls --cert=tls.crt --key=tls.key
```

Every release, migrator first:

```bash
kubectl -n nova-dev delete job chat-migrator --ignore-not-found
kubectl apply -k deploy/k8s/overlays/dev/migrator
kubectl -n nova-dev wait --for=condition=complete job/chat-migrator --timeout=10m
kubectl apply -k deploy/k8s/overlays/dev/api
kubectl -n nova-dev rollout status deployment/chat-service
```

If `wait` fails, read `kubectl -n nova-dev logs job/chat-migrator` and do not roll out the API.

## Known limits

- Prod runs two replicas: without `Realtime__RedisConnectionString` a live event only reaches clients of the instance that produced it.
- A lost live event is not resent; clients catch up through `/messages/sync`.
- Transfer invitations are marked expired once a minute. A late answer is refused right away.
- Guest session creation is limited per address and per instance.
- Outgoing traffic is not restricted, because dependency addresses differ per cluster.
- The Vault token is a long-lived Secret; renew and rotate it.
