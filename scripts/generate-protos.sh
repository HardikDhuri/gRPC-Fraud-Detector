#!/bin/bash
set -e

PROTO_DIR=./proto
PROTO_FILE=fraud.proto

# Go
protoc \
  -I=$PROTO_DIR \
  --go_out=./services/risk-engine/proto \
  --go_opt=paths=source_relative \
  --go-grpc_out=./services/risk-engine/proto \
  --go-grpc_opt=paths=source_relative \
  $PROTO_DIR/$PROTO_FILE

# Python
python3 -m grpc_tools.protoc \
  -I=$PROTO_DIR \
  --python_out=./services/anomaly-service/proto \
  --grpc_python_out=./services/anomaly-service/proto \
  $PROTO_DIR/$PROTO_FILE

echo "Proto files generated successfully."