FROM golang:1.22-alpine AS build

WORKDIR /app

COPY go.mod go.sum ./
RUN go mod download

COPY . .

RUN go build -o risk-service ./cmd/server

FROM alpine:latest

WORKDIR /app

COPY --from=build /app/risk-service .

EXPOSE 50051

CMD ["./risk-service"]