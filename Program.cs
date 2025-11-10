string mensagemDeBoasVindas = "Bem Vindo ao Batles Hagen!";
List<string> listaPersonagens = new List<string> { "Guerreiro", "Mago", "Arqueiro" };
void ExbirLogo()
{
    Console.WriteLine(@"
█▄▄ ▄▀█ ▀█▀ █░░ █▀▀ █▀   █░█ ▄▀█ █▀▀ █▀▀ █▄░█
█▄█ █▀█ ░█░ █▄▄ ██▄ ▄█   █▀█ █▀█ █▄█ ██▄ █░▀█");
   
    ExibirTitulo(mensagemDeBoasVindas);
}
void ExibirMenu()
{
    ExbirLogo();

    Console.WriteLine($"Digite 1 para registrar um personagem: ");
    Console.WriteLine("Digite 2 para exibir a lista de personagens: ");
    Console.WriteLine("Digite 3 para escolher um personagem: ");
    Console.WriteLine("Digite 4 para sair");
    

    Console.WriteLine();


    Console.Write($"Opção escolhida: ");
    string opcaoEscolhida = Console.ReadLine()!;
    int opcaoEscolhidaNumerica = int.Parse(opcaoEscolhida);
    switch (opcaoEscolhidaNumerica)
    {
        case 1: RegistrarClasse();
            break;
        case 2: MostrarPersonagens();
            break;
        case 3: Console.WriteLine($"Arqueiro");
            break;
        case 4: Console.WriteLine($"Sair");
            break;
        //default: Console.WriteLine("Opção in3válida!");
    }
    Thread.Sleep(1000);

}

void RegistrarClasse()
{       
    Console.Clear();
    ExibirTitulo("Registrar Classe");
    Console.Write("\nDigite o nome da classe que deseja registrar: ");
    string nomeDaClasse = Console.ReadLine()!;
    listaPersonagens.Add(nomeDaClasse);
    Console.WriteLine($"\nA classe {nomeDaClasse} foi registrada com sucesso!");
    Thread.Sleep(1000);
    Console.Clear();
    ExibirMenu();
}

void MostrarPersonagens()
{
    Console.Clear();
    Console.WriteLine($"\nLista de Personagens: ");
    ExibirTitulo("Digite o nome da classe que deseja escolher: ");
    foreach (string personagens in listaPersonagens)
    {
        Console.WriteLine($"Personagem: {personagens}");
    }
    Console.WriteLine("\nDigite uma tecla para voltar ao menu principal");
    Console.ReadKey();
    Console.Clear();
    Thread.Sleep(1000);
    ExibirMenu();
}

void ExibirTitulo(string titulo)
{
    int quantidadeDeLetras = titulo.Length;
    string hifem = string.Empty.PadLeft(quantidadeDeLetras, '-'); //Caracteres são aspas simples.
    Console.WriteLine(hifem);
    Console.WriteLine(titulo);
    Console.WriteLine(hifem + "\n");
}

ExibirMenu();

