SOLUTION := WeatherReport.sln

.PHONY: restore build test run docker-up docker-down

restore:
	dotnet restore $(SOLUTION) --locked-mode

build: restore
	dotnet build $(SOLUTION) -c Release --no-restore

test: build
	dotnet test $(SOLUTION) -c Release --no-build

run:
	dotnet run --project WeatherReport/WeatherReport.csproj

docker-up:
	docker compose up --build -d

docker-down:
	docker compose down
