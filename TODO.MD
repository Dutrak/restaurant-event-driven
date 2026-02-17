# 🚀 To-Do List - RestaurantApp

Este checklist organiza a implementação do **Monolito Modular** orientado a eventos, utilizando **.NET 10**, **Aspire**, **MassTransit** e **PostgreSQL**.

---

## 🛠️ 1. Configuração de Infraestrutura e Arquitetura

Foco em preparar o ambiente de desenvolvimento e a base técnica para a comunicação entre módulos.

### **Projeto e Orquestração (Aspire)**
- [X] Configurar o `AppHost.cs` para gerenciar os containers do **RabbitMQ** e **PostgreSQL**.
- [X] Garantir que o `ServiceDefaults` esteja injetando as configurações de resiliência e service discovery

### **Base de Dados e Persistência**
- [X] Criar migrações iniciais para o `OrderDbContext` utilizando o schema `orders`.
- [X] Configurar o suporte ao **Transactional Outbox** (InboxState, OutboxMessage, OutboxState) no DbContext de Pedidos.
- [X] Implementar o `MenuDbContext` com schema `menu`.
- [X] Implementar o `AnalyticsDbContext` com schema `analytics`.

### **Mensageria (MassTransit)**
- [X] Definir os contratos de eventos (Records) no projeto `Shared/Contracts` (ex: `OrderPlaced`).
- [X] Configurar o barramento de mensagens (Bus) para usar RabbitMQ através da conexão fornecida pelo Aspire.
- [X] Implementar a configuração global de Consumers para que cada módulo registre seus próprios ouvintes de eventos.

---

## 🍱 2. Requisitos Funcionais e Regras de Negócio

Implementação das funcionalidades por módulo, seguindo as regras de domínio.

### **Módulo de Menu (Catálogo)**
- [ ] **Categorias:** Implementar CRUD de categorias com campo `DisplayOrder` para ordenação.
- [ ] **Produtos:** Implementar CRUD de produtos vinculados a categorias.
- [ ] **Controle de Disponibilidade:** Criar endpoint para o admin ativar/desativar produtos (flag `IsAvailable`).
- [ ] **Filtros de Cardápio:** Garantir que a listagem para o cliente oculte itens desativados ou categorias sem produtos.

### **Módulo de Order (Vendas e Ciclo de Vida)**
- [ ] **Checkout (Cliente):** Implementar o endpoint de criação de pedido usando apenas o telefone do cliente.
- [ ] **Snapshotting (RN):** Garantir que ao adicionar um item, o nome e preço unitário sejam copiados do Menu para o `OrderItem`.
- [ ] **Máquina de Estados:** Implementar a lógica de transição de status (`Pending` -> `Preparing` -> `Ready` -> `Delivered`).
- [ ] **Log de Histórico:** Criar entidade e lógica para registrar cada mudança de status com timestamp.
- [ ] **Consulta Cliente:** Criar endpoint de busca de histórico e status atual filtrado pelo telefone.

### **Módulo de Analytics (Inteligência de Dados)**
- [ ] **Consumo de Eventos:** Implementar o Consumer para o evento `OrderPlaced`.
- [ ] **Projeção de Faturamento:** Criar lógica para atualizar a entidade `DailySalesSummary` a cada novo pedido faturado.
- [ ] **Ranking de Produtos:** Implementar contador de vendas por produto na entidade `ProductRanking`.
- [ ] **Dashboard Admin:** Criar endpoints de leitura rápida para retornar os totais diários e o Top 5 produtos mais vendidos.

---

## 🏁 3. Validação e Qualidade
- [ ] Validar a resiliência: Desligar o consumidor de Analytics e verificar se os pedidos continuam sendo criados (Outbox garantindo a entrega posterior).
- [ ] Testar a consistência eventual: Verificar o tempo de atualização do dashboard após a criação de um pedido.
- [ ] Documentar os endpoints principais no Swagger (habilitado via Aspire/ServiceDefaults).
