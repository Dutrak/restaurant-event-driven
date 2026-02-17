# 🍴 RestaurantApp - Monolito Modular Orientado a Eventos

Este projeto é um backend desenvolvido em **.NET 10** focado em demonstrar práticas avançadas de **Event-Driven Architecture (EDA)** e **Domain-Driven Design (DDD)**. O sistema gerencia o fluxo completo de um restaurante, desde o cardápio até o faturamento, utilizando uma abordagem de desacoplamento entre módulos.

## 🏗️ Arquitetura do Sistema

O sistema é organizado como um **Monolito Modular**, onde cada módulo possui seu próprio domínio, lógica de negócio e esquema de banco de dados, comunicando-se de forma assíncrona.

### Módulos Principais
* **Menu (Catálogo):** Responsável pela gestão de produtos e categorias. Define o que está disponível para venda.
* **Order (Pedidos):** Gerencia o ciclo de vida dos pedidos, desde a criação até a entrega final.
* **Analytics (Inteligência):** Consome eventos para gerar relatórios de faturamento e rankings de produtos de forma reativa.

---

## 🚀 Tecnologias e Ferramentas

* **Runtime:** .NET 10.
* **Orquestração:** **.NET Aspire** para gerenciamento de containers e infraestrutura de desenvolvimento.
* **Mensageria:** **MassTransit** com **RabbitMQ** para a coreografia de eventos entre os módulos.
* **Banco de Dados:** **PostgreSQL** com separação por esquemas lógicos (`menu`, `orders`, `analytics`).
* **Persistência:** Entity Framework Core com implementação de **Transactional Outbox** para garantir a entrega de mensagens.

---

## 📋 Funcionalidades e Regras de Negócio

### 1. Gestão de Pedidos (Módulo Order)
* **Identificação Simplificada:** O cliente utiliza apenas o número de telefone (`CustomerPhone`) para realizar e consultar pedidos, eliminando a necessidade de senhas.
* **Máquina de Estados:** Controle rigoroso dos status do pedido (Pending, Preparing, Ready, Delivered, Canceled).
* **Snapshot de Dados:** No momento da compra, o nome e o preço unitário do produto são copiados para o item do pedido (`OrderItem`), garantindo que alterações futuras no cardápio não afetem o histórico financeiro.

### 2. Painel Administrativo (Módulos Menu e Analytics)
* **Controle de Cardápio:** Criação de categorias e produtos com controle de disponibilidade em tempo real.
* **Dashboard Reativo:** Visualização de faturamento diário e itens mais vendidos, atualizados via eventos `OrderPlaced`.

### 3. Resiliência e Consistência
* **Outbox Pattern:** As mensagens de eventos são gravadas na mesma transação do banco de dados do pedido, garantindo que o evento só seja publicado se a gravação for bem-sucedida.

---

## 🛠️ Como Executar

O projeto utiliza o **.NET Aspire** para simplificar a execução da infraestrutura local (Postgres e RabbitMQ).

1.  Certifique-se de ter o **Docker** instalado e rodando.
2.  Navegue até o projeto host:
    ```bash
    cd Restaurant.AppHost
    ```
3.  Inicie a aplicação:
    ```bash
    dotnet run
    ```
4.  Acesse o **Dashboard do Aspire** através da URL gerada no console para monitorar os recursos e logs.