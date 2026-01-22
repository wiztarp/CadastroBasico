using CadastroBasico.Controllers;
using CadastroBasico.Services;
using CadastroBasico.Model;

// ====== Montagem (instâncias) ======
var service = new PessoaService();
var controller = new PessoaController(service);

// ====== Menu ======
while (true)
{
    Console.Clear();
    Console.WriteLine("=== Cadastro de Pessoas ===");
    Console.WriteLine("1 - Cadastrar pessoa");
    Console.WriteLine("2 - Listar pessoas");
    Console.WriteLine("3 - Editar pessoa");
    Console.WriteLine("4 - Excluir pessoa");
    Console.WriteLine("0 - Sair");
    Console.Write("Escolha: ");

    string opcao = Console.ReadLine()?.Trim() ?? "";

    if (opcao == "0")
        break;

    switch (opcao)
    {
        case "1":
            CadastrarPessoa(controller);
            break;

        case "2":
            ListarPessoas(controller);
            break;

        case "3":
            EditarPessoa(controller);
            break;

        case "4":
            ExcluirPessoa(controller);
            break;

        default:
            Console.WriteLine("Opção inválida.");
            Pausa();
            break;
    }
}

// ====== FUNÇÕES DA UI ======

static void CadastrarPessoa(PessoaController controller)
{
    Console.Clear();
    Console.WriteLine("=== Cadastrar Pessoa ===");

    Console.Write("Nome: ");
    string nome = Console.ReadLine() ?? "";

    Console.Write("Idade: ");
    string idadeTexto = Console.ReadLine() ?? "";

    Console.Write("CPF: ");
    string cpf = Console.ReadLine() ?? "";

    if (!int.TryParse(idadeTexto, out int idade))
    {
        Console.WriteLine("Idade inválida. Digite um número.");
        Pausa();
        return;
    }

    try
    {
        Pessoa pessoa = controller.Cadastrar(nome, idade, cpf);
        Console.WriteLine();
        Console.WriteLine($"✅ Pessoa cadastrada com sucesso! ID: {pessoa.Id}");
        Pausa();
    }
    catch (Exception ex)
    {
        Console.WriteLine();
        Console.WriteLine($"❌ Erro ao cadastrar: {ex.Message}");
        Pausa();
    }
}

static void ListarPessoas(PessoaController controller)
{
    Console.Clear();
    Console.WriteLine("=== Lista de Pessoas ===");

    List<Pessoa> pessoas = controller.Listar();

    if (pessoas.Count == 0)
    {
        Console.WriteLine("Nenhuma pessoa cadastrada.");
        Pausa();
        return;
    }

    foreach (var p in pessoas)
    {
        Console.WriteLine($"ID: {p.Id} | Nome: {p.Nome} | Idade: {p.Idade} | CPF: {p.Cpf}");
    }

    Pausa();
}

static void EditarPessoa(PessoaController controller)
{
    Console.Clear();
    Console.WriteLine("=== Editar Pessoa ===");

    Console.Write("Digite o ID da pessoa: ");
    string idTexto = Console.ReadLine() ?? "";

    if (!int.TryParse(idTexto, out int id))
    {
        Console.WriteLine("ID inválido. Digite um número.");
        Pausa();
        return;
    }

    try
    {
        // 1) Mostra a pessoa atual
        Pessoa atual = controller.BuscarPorId(id);
        Console.WriteLine();
        Console.WriteLine("Pessoa encontrada:");
        Console.WriteLine($"ID: {atual.Id} | Nome: {atual.Nome} | Idade: {atual.Idade} | CPF: {atual.Cpf}");
        Console.WriteLine();

        // 2) Pede novos dados
        Console.Write("Novo nome: ");
        string novoNome = Console.ReadLine() ?? "";

        Console.Write("Nova idade: ");
        string novaIdadeTexto = Console.ReadLine() ?? "";
        if (!int.TryParse(novaIdadeTexto, out int novaIdade))
        {
            Console.WriteLine("Idade inválida. Digite um número.");
            Pausa();
            return;
        }

        Console.Write("Novo CPF: ");
        string novoCpf = Console.ReadLine() ?? "";

        // 3) Confirmação
        Console.Write("Confirmar edição? (S/N): ");
        string conf = (Console.ReadLine() ?? "").Trim().ToUpperInvariant();

        if (conf != "S")
        {
            Console.WriteLine("Edição cancelada.");
            Pausa();
            return;
        }

        // 4) Edita
        Pessoa editada = controller.Editar(id, novoNome, novaIdade, novoCpf);

        Console.WriteLine();
        Console.WriteLine("✅ Pessoa editada com sucesso:");
        Console.WriteLine($"ID: {editada.Id} | Nome: {editada.Nome} | Idade: {editada.Idade} | CPF: {editada.Cpf}");
        Pausa();
    }
    catch (Exception ex)
    {
        Console.WriteLine();
        Console.WriteLine($"❌ Erro ao editar: {ex.Message}");
        Pausa();
    }
}

static void ExcluirPessoa(PessoaController controller)
{
    Console.Clear();
    Console.WriteLine("=== Excluir Pessoa ===");

    Console.Write("Digite o ID da pessoa: ");
    string idTexto = Console.ReadLine() ?? "";

    if (!int.TryParse(idTexto, out int id))
    {
        Console.WriteLine("ID inválido. Digite um número.");
        Pausa();
        return;
    }

    try
    {
        // 1) Mostra a pessoa antes de excluir
        Pessoa pessoa = controller.BuscarPorId(id);
        Console.WriteLine();
        Console.WriteLine("Pessoa encontrada:");
        Console.WriteLine($"ID: {pessoa.Id} | Nome: {pessoa.Nome} | Idade: {pessoa.Idade} | CPF: {pessoa.Cpf}");
        Console.WriteLine();

        // 2) Confirmação
        Console.Write("Tem certeza que deseja excluir? (S/N): ");
        string conf = (Console.ReadLine() ?? "").Trim().ToUpperInvariant();

        if (conf != "S")
        {
            Console.WriteLine("Exclusão cancelada.");
            Pausa();
            return;
        }

        // 3) Exclui
        controller.Excluir(id);

        Console.WriteLine();
        Console.WriteLine("✅ Pessoa excluída com sucesso!");
        Pausa();
    }
    catch (Exception ex)
    {
        Console.WriteLine();
        Console.WriteLine($"❌ Erro ao excluir: {ex.Message}");
        Pausa();
    }
}

static void Pausa()
{
    Console.WriteLine();
    Console.WriteLine("Pressione qualquer tecla para continuar...");
    Console.ReadKey();
}
