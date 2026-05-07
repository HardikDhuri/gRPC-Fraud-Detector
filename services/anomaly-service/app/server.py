from concurrent import futures
import grpc
import sys
from pathlib import Path

sys.path.append(str(Path(__file__).resolve().parents[1] / "proto"))

import fraud_pb2
import fraud_pb2_grpc


class AnomalyService(fraud_pb2_grpc.AnomalyServiceServicer):
    def GetAnomalyScore(self, request, context):
        score = 0
        reason = "Normal transaction pattern"

        if request.amount > 1000:
            score += 50
            reason = "Amount is unusually high"

        if request.currency != "GBP":
            score += 20
            reason = "Currency differs from expected GBP"

        return fraud_pb2.AnomalyResponse(
            anomaly_score=score,
            reason=reason
        )


def serve():
    server = grpc.server(futures.ThreadPoolExecutor(max_workers=10))
    fraud_pb2_grpc.add_AnomalyServiceServicer_to_server(
        AnomalyService(),
        server
    )

    server.add_insecure_port("[::]:50052")
    server.start()

    print("Python AnomalyService running on port 50052")
    server.wait_for_termination()


if __name__ == "__main__":
    serve()