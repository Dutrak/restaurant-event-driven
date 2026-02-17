# 📝 Especificação de Requisitos e Regras de Negócio - RestaurantApp

Este documento detalha as funcionalidades e as restrições que regem o comportamento do sistema de backend do restaurante.

---

## 1. Requisitos Funcionais (RF)

Os requisitos funcionais descrevem o que o sistema deve fazer, divididos por módulos e perfis de usuário.

### 1.1 Módulo de Menu (Administrador)
* **RF01 - Gestão de Categorias:** O sistema deve permitir a criação, edição e exclusão de categorias (ex: Bebidas, Lanches).
* **RF02 - Ordenação de Cardápio:** O administrador deve poder definir a ordem de exibição das categorias através de um índice numérico.
* **RF03 - Gestão de Produtos:** O sistema deve permitir o cadastro de produtos contendo: nome, descrição, preço atual, imagem e categoria associada.
* **RF04 - Controle de Disponibilidade:** O administrador deve poder ativar ou desativar a disponibilidade de um produto (ex: item esgotado) com efeito imediato no cardápio do cliente.

### 1.2 Módulo de Order (Cliente)
* **RF05 - Identificação Simplificada:** O cliente deve poder realizar pedidos fornecendo apenas o número de telefone como identificador único.
* **RF06 - Realização de Pedido:** O cliente deve poder selecionar itens do cardápio, informar quantidades e finalizar o pedido.
* **RF07 - Consulta de Histórico:** O cliente deve poder visualizar todos os seus pedidos anteriores associados ao seu número de telefone.
* **RF08 - Rastreamento em Tempo Real:** O cliente deve poder visualizar o status atual e o histórico detalhado de mudanças de estado de um pedido específico.

### 1.3 Módulo de Order (Administrador/Painel Admin)
* **RF09 - Gestão de Pedidos Ativos:** O sistema deve listar todos os pedidos que não foram finalizados (status diferente de "Entregue" ou "Cancelado").
* **RF10 - Alteração de Status:** O administrador deve poder alterar o status de um pedido através de um clique no painel.
* **RF11 - Registro de Notas:** O administrador deve poder adicionar notas ou observações ao histórico de um status (ex: "Atraso devido à alta demanda").

### 1.4 Módulo de Analytics (Administrador)
* **RF12 - Relatório de Faturamento:** O sistema deve exibir o faturamento total acumulado por dia.
* **RF13 - Ranking de Vendas:** O sistema deve exibir uma lista dos produtos mais vendidos, ordenada por quantidade.

---

## 2. Regras de Negócio (RN)

As regras de negócio definem as restrições e políticas que o sistema deve impor.

### 2.1 Regras de Integridade de Dados
* **RN01 - Snapshot de Preço e Nome:** No momento em que um pedido é criado, o sistema deve copiar o nome e o preço unitário vigente do produto para a tabela de itens do pedido. Alterações futuras no módulo de Menu **não podem** alterar o valor de pedidos já realizados.
* **RN02 - Imutabilidade de Itens:** Após o pedido sair do status "Pendente" (Pending), nenhuma alteração na lista de itens ou quantidades do pedido é permitida.
* **RN03 - Identificação Única por Telefone:** O sistema não exige senha para clientes, mas o número de telefone deve ser validado no formato correto para garantir que o histórico seja associado ao usuário certo.

### 2.2 Regras de Fluxo e Estados (Máquina de Estados)
* **RN04 - Sequência de Status:** O fluxo de vida de um pedido deve seguir obrigatoriamente a ordem: `Pendente` -> `Em Preparo` -> `Pronto` -> `Entregue`. Não é permitido pular etapas (ex: mover de "Pendente" direto para "Pronto").
* **RN05 - Registro de Histórico:** Toda mudança de status deve gerar automaticamente um registro na tabela de histórico, contendo o status de origem, o status de destino e o horário exato da transação.

### 2.3 Regras de Arquitetura e Eventos
* **RN06 - Consistência Eventual no Analytics:** O módulo de Analytics deve ser atualizado exclusivamente via consumo de eventos (`OrderPlaced`, `OrderStatusChanged`). O sucesso da criação de um pedido não pode depender da disponibilidade imediata do banco de dados de Analytics.
* **RN07 - Garantia de Entrega (Outbox Pattern):** O sistema deve utilizar o padrão Transactional Outbox. O evento de pedido só deve ser enviado para o RabbitMQ se a gravação no banco de dados de pedidos (`orders.Orders`) for concluída com sucesso na mesma transação.
* **RN08 - Isolamento de Domínio:** O módulo de Orders não deve possuir chaves estrangeiras (FK) físicas para as tabelas do módulo de Menu no banco de dados, utilizando apenas o `ProductId` (Guid) para manter o desacoplamento.

### 2.4 Regras de Operação
* **RN09 - Visibilidade do Cardápio:** Produtos desativados ou de categorias inativas não devem ser retornados nas consultas de cardápio do cliente.
* **RN10 - Cancelamento:** Um pedido só pode ser cancelado enquanto estiver nos status "Pendente" ou "Em Preparo".