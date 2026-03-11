HospitalPantryCrud - Gestão de Almoxarifado
==============================================

Este projeto é uma API desenvolvida para o controle de estoque de um hospital. O objetivo é gerenciar a entrada e saída de itens (como gazes, seringas e medicamentos) de forma segura e organizada, utilizando a **Arquitetura Hexagonal**.

O que o projeto faz?
-----------------------

O sistema permite o controle total do inventário hospitalar através de:

*   **Cadastro de Itens:** Adição de novos materiais ao catálogo.
    
*   **Movimentação de Estoque:** Entrada e saída (baixa) de quantidades.
    
*   **Consulta:** Listagem geral e busca por descrição do item.
    

Regras de Negócio (Validações)
----------------------------------

Para garantir a integridade do estoque, o sistema possui as seguintes travas:

*   **Entrada Segura:** Não é permitido cadastrar itens com quantidade inicial negativa.
    
*   **Estoque Mínimo:** O sistema impede saídas de estoque que deixariam o saldo negativo.
    

Testando as Funcionalidades (Swagger)
----------------------------------------

Abaixo estão os testes realizados nos principais endpoints da API:

### 1\. Adicionando um Novo Item (POST)

Neste teste, cadastramos um item no almoxarifado informando nome, descrição e quantidade inicial.

![Registo de Aluno](Assets/Post.png)


### 2\. Validação de Quantidade Negativa

Teste comprovando que o sistema bloqueia a entrada de valores negativos, retornando um erro amigável.

![Registo de Aluno](Assets/Postnegativo.png)

### 3\. Listagem de Estoque (GET)

Visualização de todos os itens persistidos no banco de dados MySQL.

![Registo de Aluno](Assets/getall.png)

🛠️ Tecnologias
---------------

*   **Linguagem:** C# (.NET 9)
    
*   **Arquitetura:** Hexagonal (Ports and Adapters)
    
*   **Banco de Dados:** MySQL / MariaDB (XAMPP)
    
*   **Documentação:** Swagger
