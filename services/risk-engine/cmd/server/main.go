package main

import (
	"context"
	"log"
	"net"

	fraudpb "risk-engine/proto"

	"google.golang.org/grpc"
)

type riskServer struct {
	fraudpb.UnimplementedRiskServiceServer
}

func (s *riskServer) GetRiskScore(
	ctx context.Context,
	req *fraudpb.TransactionRequest,
) (*fraudpb.RiskResponse, error) {
	score := int32(0)
	rules := []string{}

	if req.Amount > 1000 {
		score += 40
		rules = append(rules, "HIGH_AMOUNT")
	}

	if req.Country != "UK" {
		score += 20
		rules = append(rules, "NON_UK_TRANSACTION")
	}

	return &fraudpb.RiskResponse{
		RiskScore:      score,
		TriggeredRules: rules,
	}, nil
}

func main() {
	listener, err := net.Listen("tcp", ":50051")
	if err != nil {
		log.Fatalf("failed to listen: %v", err)
	}

	server := grpc.NewServer()

	fraudpb.RegisterRiskServiceServer(server, &riskServer{})

	log.Println("Go RiskService running on port 50051")

	if err := server.Serve(listener); err != nil {
		log.Fatalf("failed to serve: %v", err)
	}
}