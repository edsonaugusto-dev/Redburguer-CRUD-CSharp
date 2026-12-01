# RedBurguer | Sistema de Gerenciamento

Sistema desktop desenvolvido como projeto acadêmico do curso técnico de Informática do COTEMIG, com o objetivo de gerenciar as operações de uma hamburgueria.

## Tecnologias utilizadas

- C#
- Windows Forms
- MySQL
- MySql.Data
- JSON
- Visual Studio

## Funcionalidades

- Autenticação de administradores.
- Cadastro, consulta, alteração e exclusão de registros (CRUD).
- Gerenciamento de usuários, endereços, produtos e pedidos.
- Importação de pedidos em formato JSON.
- Integração com banco de dados relacional.

## Como executar

1. Baixe ou clone este repositório.
2. Execute o arquivo `Codigo_MySQL_RedBurguer.sql`, localizado na pasta `BD e JSON`, no MySQL Workbench.
3. Abra o arquivo `RedBurguer.sln` no Visual Studio.
4. Restaure as dependências do projeto.
5. Configure a conexão com o MySQL na classe `Conexao.cs`, conforme seu ambiente.
6. Execute a aplicação.

## Acesso de demonstração

- Usuário: `Edson`
- Senha: `123`

Credenciais destinadas exclusivamente ao ambiente acadêmico de demonstração. O administrador correspondente deve estar cadastrado no banco de dados.

## Objetivo acadêmico

Aplicar conhecimentos de programação orientada a objetos, interfaces gráficas, bancos de dados relacionais, operações CRUD e integração de dados entre sistemas.
