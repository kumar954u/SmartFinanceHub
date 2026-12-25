# SmartFinanceHub

# SmartFinanceHub

Microservices based loan eligibility system built with ASP.NET Core and YARP API Gateway.

## Architecture

```
Client
  |
  v
ApiGateway (YARP)        https://localhost:7151
  |                |
  v                v
Loan Service       Emi Service
https://localhost:7078   https://localhost:7088
  |
  |  (calls Emi Service to calculate EMI)
  +--------------------> Emi Service
```

Client only talks to the Gateway. Gateway routes the request to the
correct service based on the URL path.

## Services

| Service | Port | Responsibility |
| --- | --- | --- |
| ApiGateway | 7151 | Single entry point, routing with YARP |
| Loan Service | 7078 | Loan eligibility check |
| Emi Service | 7088 | EMI calculation |

## How Routing Works

Routes and clusters are defined in `ApiGateway/appsettings.json`
under the `ReverseProxy` section.

- `/api/Loan/{**catch-all}` goes to `loan-cluster`
- `/api/Emi/{**catch-all}` goes to `emi-cluster`

Note: `Clusters` must be inside `ReverseProxy`, and every destination
address must end with a slash, for example `https://localhost:7078/`.

## API

### Check Loan Eligibility

```
POST https://localhost:7151/api/Loan/check-elegibility
Content-Type: application/json
```

Request:

```json
{
  "amount": 500000,
  "rate": 10,
  "months": 60,
  "monthlyIncome": 50000,
  "existingEmi": 0
}
```

Response:

```json
{
  "isEligible": true,
  "maxAllowedEmi": 25000.0,
  "newEmi": 10623.52,
  "totalEmi": 10623.52
}
```

Eligibility rule: total EMI must not exceed 50% of monthly income.

## How to Run

1. Open the solution in Visual Studio.
2. Set multiple startup projects: ApiGateway, Loan Service, Emi Service.
3. Press Start. All three services should show `Now listening`.
4. Test through the Gateway only, not directly on service ports.

### Testing from PowerShell

Browser address bar can only send GET, so POST is tested from PowerShell:

```powershell
cd $HOME
Set-Content body.json '{"amount":500000,"rate":10,"months":60,"monthlyIncome":50000,"existingEmi":0}'
curl.exe -k -X POST "https://localhost:7151/api/Loan/check-elegibility" -H "Content-Type: application/json" -d "@body.json"
```

## Roadmap

- [x] Emi Service
- [x] Loan Service
- [x] API Gateway with YARP
- [ ] Move hardcoded service URLs to appsettings.json
- [ ] Auth Service with JWT, role based authorization
- [ ] Action filters for logging and exception handling
- [ ] AI Assistant Service with LLM agent and tool calling
- [ ] RAG over loan policy documents
- [ ] Run services on separate machines, load balancing with multiple destinations
- [ ] Docker

## Tech Stack

- ASP.NET Core Web API
- YARP (Yet Another Reverse Proxy)
- Ollama with llama3.1:8b for local LLM (planned)
