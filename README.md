# 🛡️ Validador de CPF - Azure Functions (.NET 8)

Projeto desenvolvido para o desafio de laboratório da trilha **AZ-204 (Developing Solutions for Microsoft Azure)** na plataforma DIO.

## 📋 Descrição do Projeto
Este microserviço é uma **Azure Function** (Isolated Worker Model) que recebe um CPF via requisição HTTP POST e valida se o formato e a numeração são consistentes.

## 🛠️ Especificações Técnicas
- **Runtime:** .NET 8.0 (LTS)
- **SDK Fixado:** 8.0.417 (via `global.json`)
- **Arquitetura:** Serverless (FaaS)
- **Ambiente de Testes:** Postman

## 🚀 Como Executar
1. Certifique-se de ter o **.NET SDK 8.0.417** instalado.
2. No terminal, execute:
   ```bash
   npx func host start