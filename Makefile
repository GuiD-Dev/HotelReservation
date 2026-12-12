ensure-docker-network:
	docker network inspect hotel-reservation >/dev/null 2>&1 || docker network create hotel-reservation

init-db: ensure-docker-network
	docker run --name hotel-reservation-db \
		--network hotel-reservation \
		-p 5432:5432 \
		-e POSTGRES_USER=postgres \
		-e POSTGRES_PASSWORD=1234 \
		-e POSTGRES_DB=hotel_reservation_db \
		-d postgres:18-alpine

connect-db-to-network: ensure-docker-network
	docker inspect --format '{{json .NetworkSettings.Networks}}' hotel-reservation-db | grep -q '"hotel-reservation"' || docker network connect hotel-reservation hotel-reservation-db

add-migration:
	dotnet ef migrations add $(NAME) \
		--project Server/Server.Infrastructure \
		--startup-project Server/Presentation

apply-migrations:
	dotnet ef database update \
		--project Server/Server.Infrastructure \
		--startup-project Server/Presentation

build-dev-server:
	docker build -f docker/server.development.dockerfile -t hotel-reservation-server .

run-dev-server: connect-db-to-network
	docker run -it --rm \
		--name hotel-reservation-server \
		--network hotel-reservation \
		-p 5000:5000 \
		-v $(shell pwd)/Server:/home/app \
		hotel-reservation-server

build-frontend:
	docker build -f docker/frontend.dockerfile -t hotel-reservation-frontend .