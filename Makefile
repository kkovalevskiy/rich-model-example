.PHONY: dev down logs

dev:
	docker compose -f docker-compose.yaml up -d --wait

down:
	docker compose -f docker-compose.yaml down

logs:
	docker compose -f docker-compose.yaml logs -f postgres
