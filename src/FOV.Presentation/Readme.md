## Add Migration

`dotnet ef migrations add IdentityUser -s .\FOV.Presentation\  -p .\FOV.Infrastructure\`

## Run Project
### Docker
`docker-compose up -d`

### Database migrate 
`dotnet ef database update -s .\FOV.Presentation\  -p .\FOV.Infrastructure\`

### Bootstrap settings
Default administrator seeding is disabled by default.
Enable it explicitly only for local bootstrap or disposable environments:

```json
"Bootstrap": {
  "SeedDefaultAdmin": true
}
```

## Connect in RedisInsight and PgAdmin4
Use environment-specific credentials from local configuration or secret storage.
Do not use default `admin/admin` credentials in production.

## Example local connections
Host=127.0.0.1;Port=5433;Database=RestaurantManagementDatabase;Username=<local-user>;Password=<local-password>;

## Example docker connections
Host=fov_database;Port=5432;Database=RestaurantManagementDatabase;Username=<container-user>;Password=<container-password>;