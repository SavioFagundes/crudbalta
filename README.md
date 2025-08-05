# crudbalta

Este é um projeto de exemplo que demonstra a criação de um CRUD (Create, Read, Update, Delete) utilizando tecnologias .NET. O projeto foi desenvolvido como parte de um curso ou estudo, com foco em operações básicas de persistência de dados.

## Tecnologias Utilizadas

* **Linguagens:** C#, HTML, CSS, JavaScript
* **Framework:** .NET 8.0
* **Banco de Dados:** SQLite (pelo que os arquivos `.db` indicam)
* **Ferramentas de Desenvolvimento:** Visual Studio

## Funcionalidades

O projeto implementa as operações básicas de um CRUD:

* **Create (Criar):** Adicionar novos registros ao banco de dados.
* **Read (Ler):** Visualizar a lista de registros existentes.
* **Update (Atualizar):** Modificar informações de um registro.
* **Delete (Excluir):** Remover registros do banco de dados.

## Estrutura do Projeto

* `Areas/Identity/`: Contém páginas e funcionalidades relacionadas à identidade e autenticação do usuário.
* `Data/`: Inclui o contexto do banco de dados e as migrações.
* `Models/`: Define as classes de modelo que representam as entidades do banco de dados.
* `Pages/`: Contém as páginas Razor que compõem a interface do usuário.
* `wwwroot/`: Armazena arquivos estáticos, como CSS, JavaScript e imagens.

## Como Executar o Projeto Localmente

1.  **Pré-requisitos:**
    * Ter o SDK do .NET 8.0 instalado.
    * Ter o Visual Studio instalado (ou um editor de código compatível).

2.  **Clonar o repositório:**

    ```bash
    git clone https://github.com/SavioFagundes/crudbalta.git
    ```

3.  **Navegar até a pasta do projeto:**

    ```bash
    cd crudbalta
    ```

4.  **Restaurar as dependências:**

    ```bash
    dotnet restore
    ```

5.  **Executar o projeto:**

    ```bash
    dotnet run
    ```

6.  Abra seu navegador e acesse a URL que será exibida no console (geralmente `https://localhost:xxxx`).

## Contribuição

Contribuições são bem-vindas! Sinta-se à vontade para abrir uma *issue* ou enviar um *pull request*.

---

*Este README foi gerado com base na análise dos arquivos e estrutura do repositório. Por se tratar de um projeto sem descrição oficial, algumas informações são inferidas.*
