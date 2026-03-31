---
title: "Product Brief: url_shortner"
status: "draft"
created: "2026-03-30T21:58:00Z"
updated: "2026-03-30T21:58:00Z"
inputs: 
  - "_bmad-output/brainstorming/brainstorming-session-2026-03-30-2104.md"
  - "_bmad-output/planning-artifacts/research/market-competitor-scale-2026-03-30.md"
---

# Product Brief: Internal High-Scale URL Shortener

## Executive Summary

We are building a robust, enterprise-grade URL shortening and link management platform—designed to handle **10M+ requests per day** with a target of **sub-50ms redirect latency**. Unlike third-party SaaS solutions (e.g., Bitly, TinyURL), this is an **Internal Enterprise Tool** designed to keep 100% of our organization's sensitive click-stream and redirection history within our own private firewalls.

By leveraging a high-performance **.NET 8** backend with **PostgreSQL sharding (Citus)** and **Redis HybridCache**, we are creating a "security fortress" that empowers our internal teams with trusted, branded links while providing stakeholders with deep, private data governance.

## The Problem

Today, our organization either relies on external third-party URL shorteners or lacks a centralized, high-scale solution. This presents three critical risks:

1.  **Data Privacy at Risk**: Every click on an external short link sends sensitive metadata (IPs, locations, device info) to third-party providers, which is unacceptable for our internal governance standards.
2.  **Scalability Bottlenecks**: High-volume campaigns (reaching 10M+ reqs/day) can be prohibitively expensive or performance-limited on standard SaaS tiers.
3.  **Fragmented Branding**: Without a centralized internal tool, different departments use various "free" or isolated tools, leading to a fragmented and untrusted internal link landscape.

## The Solution

An in-house, high-performance link management service that prioritizes **redirection speed** and **data ownership**.

*   **Internal Fortress**: Hosted entirely within our private infrastructure, ensuring no 3rd-party access to our user's click-stream data.
*   **Redirect Engine**: A highly optimized .NET 8 service designed to handle massive concurrency without breaking a sweat.
*   **Simple Creation Portal**: A clean, intuitive internal UI where any authorized user can create secure, branded links in seconds.

## What Makes This Different

*   **Extreme .NET 8 Performance**: While most shorteners use Python or Go, we are leveraging .NET 8's **Minimal APIs** and **HybridCache** to hit "giant-level" latency targets. We prioritize the "Read Path" to ensure sub-50ms redirects even under peak load.
*   **Actionable Security Intelligence**: By keeping the click-stream in-house, we enable **Real-time Anomaly Detection**. We can identify internal phishing attempts or suspicious redirect patterns that third-party tools would miss.
*   **Absolute Data Ownership**: Our "moat" is total control. Every byte of redirection metadata stays within our private firewalls, ensuring 100% compliance with internal data governance policies.

## Who This Serves

*   **Internal Marketing & Comms Teams**: Who need branded, trusted links for internal campaigns.
*   **IT & Security Operations (SecOps)**: Who gain a new visibility layer into how internal links are used and shared.
*   **Application Developers**: Who need a high-performance API for automated internal workflows.

## Success Criteria

*   **Technical Performance**: Consistent **sub-50ms redirect latency** (p95) at peak load (10M+ req/day).
*   **Identity & Access**: 100% integration with our **Internal SSO/IAM** for all creation and management actions.
*   **Reliability**: 99.99% uptime for the redirect engine, verified by continuous k6 performance gating.

## Scope

### In for V1 (MVP)
*   High-scale redirect engine (.NET 8 + Redis).
*   PostgreSQL sharded data store for link persistence (Citus or App-level).
*   **SSO-Integrated** Creation Portal (Internal Web UI).
*   Basic redirect analytics and **Security Anomaly Flags**.

### Out for V1
*   Public-facing API (Internal-only for V1).
*   A/B Testing or complex geo-routing rules.
*   Custom "Go/Link" alias management (reserved for V2).

## Vision

If successful, this platform becomes the **central nervous system** for all internal communication and data-path management. It will evolve into a sophisticated **Intelligent Routing Engine**, automatically optimizing traffic across our global infrastructure based on the real-time insights we've secured within our own firewalls.
