# forexAlertSystem
Real-time forex notifications with SignalR, MediatR (CQRS), and PostgreSQL.


 ## Real-Time Forex Notification System

This project is a **.NET 8 Web API** that delivers real-time forex price updates using **SignalR** and **MediatR (CQRS pattern)**.
It consumes live market data from the Finnhub WebSocket API and broadcasts exchange rate updates every **500ms** to subscribed users via SignalR groups.
The application is secured with **JWT Bearer Authentication**, uses **EF Core with PostgreSQL** for persistence, and logs activities using **Serilog**.
Users can subscribe/unsubscribe to specific currency pairs (e.g., EURUSD, GBPUSD), while subscription audits and price tick data are stored in PostgreSQL.
Designed with clean architecture principles, background services efficiently handle WebSocket ingestion, in-memory caching, and real-time broadcasting.
