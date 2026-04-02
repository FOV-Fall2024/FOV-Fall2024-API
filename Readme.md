
run docker 
`docker-compose --project-name fov up -d`

build docker project file 
`docker build -t fovpresentation -f src/FOV.Presentation/Dockerfile .`

grafana logging
`http://localhost:3000/d/KdDACDp4z/asp-net-core?orgId=1&refresh=10s`

els
`http://localhost:5601/app/home#/`

## Production notes
- keep secrets out of tracked files and inject them via environment variables or secret stores
- do not ship default credentials for Postgres, Grafana, or seeded administrator accounts
- run database seeding explicitly and only in environments where bootstrap data is intended
