namespace AgregacaoComposicao;

// =================================================================================
// CONCEITO: RELACIONAMENTO DE AGREGAÇÃO
// =================================================================================
// A Agregação é um relacionamento "TEM-UM" onde as classes são independentes.
// A classe "parte" pode existir fora da classe "todo".
//
// Analogia: Um Time TEM jogadores.
// - O Time (classe 'todo') é formado por Jogadores (classe 'parte').
// - Se o time for desfeito, os jogadores ainda existem e podem ir para outros times.
// - O ciclo de vida de um Jogador não depende do ciclo de vida do Time.
// =================================================================================

/// <summary>
/// Representa a classe "parte" (Jogador).
/// Um jogador tem um nome e pode existir com ou sem um time.
/// </summary>
public class Jogador
{
    public string Nome { get; private set; }

    public Jogador(string nome)
    {
        Nome = nome;
        Console.WriteLine($"[Jogador] O jogador '{Nome}' foi criado e está pronto para jogar!");
    }

    public void Info()
    {
        Console.WriteLine($" - Jogador: {Nome}");
    }
}

/// <summary>
/// Representa a classe "todo" (Time).
/// Um time é composto por uma lista de jogadores.
/// </summary>
public class Time
{
    public string NomeTime { get; private set; }
    private List<Jogador> Jogadores { get; set; }

    public Time(string nome)
    {
        NomeTime = nome;
        Jogadores = new List<Jogador>(); // O time começa sem jogadores.
        Console.WriteLine($"\n[Time] O time '{NomeTime}' foi formado!");
    }

    /// <summary>
    /// Método para adicionar um JOGADOR EXISTENTE ao time.
    /// Isso é a chave da Agregação: o objeto Jogador é criado fora e injetado aqui.
    /// </summary>
    public void AdicionarJogador(Jogador jogador)
    {
        if (jogador != null)
        {
            Jogadores.Add(jogador);
            Console.WriteLine($"[Time] O jogador '{jogador.Nome}' entrou para o time '{NomeTime}'.");
        }
    }

    /// <summary>
    /// Exibe a lista de jogadores do time.
    /// </summary>
    public void ListarJogadores()
    {
        Console.WriteLine($"\n--- Escalacão do Time: {NomeTime} ---");
        if (Jogadores.Count == 0)
        {
            Console.WriteLine("O time não tem jogadores no momento.");
            return;
        }

        foreach (var jogador in Jogadores)
        {
            jogador.Info();
        }
        Console.WriteLine("--------------------------------------");
    }
}


// =================================================================================
// CONCEITO: RELACIONAMENTO DE COMPOSIÇÃO
// =================================================================================
// A Composição é um relacionamento "TEM-UM" forte, onde as classes são dependentes.
// A classe "parte" não pode existir sem a classe "todo".
//
// Analogia: Um Carro TEM um Motor.
// - O Carro (classe 'todo') precisa de um Motor (classe 'parte') para funcionar.
// - O Motor é criado QUANDO o Carro é fabricado.
// - Se o Carro for para o ferro-velho (destruído), o seu motor específico vai junto.
// - O ciclo de vida do Motor depende estritamente do ciclo de vida do Carro.
// =================================================================================

/// <summary>
/// Representa a classe "parte" (Motor).
/// Este motor é específico para um carro e não existe sozinho.
/// Note que a classe pode ser privada ou interna ao assembly para reforçar o encapsulamento.
/// </summary>
public class Motor
{
    public string Tipo { get; private set; }

    // O construtor é chamado pela classe Carro.
    public Motor(string tipo)
    {
        Tipo = tipo;
        Console.WriteLine($"\t[Motor] Um motor do tipo '{Tipo}' foi construído.");
    }

    public void Ligar()
    {
        Console.WriteLine($"\t[Motor] Motor {Tipo} ligado. Vrum vrum!");
    }
}

/// <summary>
/// Representa a classe "todo" (Carro).
/// O Carro é responsável por criar e gerenciar sua própria instância de Motor.
/// </summary>
public class Carro
{
    public string Modelo { get; private set; }
    // A instância do motor é criada e contida DENTRO do carro.
    // É 'readonly' para garantir que, uma vez criado, o motor não possa ser trocado de fora.
    private readonly Motor _motor;

    public Carro(string modelo, string tipoMotor)
    {
        Modelo = modelo;
        // PONTO CHAVE DA COMPOSIÇÃO:
        // A classe 'Carro' cria sua própria instância de 'Motor'.
        // A classe 'Motor' não é injetada de fora; ela é "composta" aqui.
        _motor = new Motor(tipoMotor);
        Console.WriteLine($"\n[Carro] Um novo carro, modelo '{Modelo}', foi fabricado com um motor '{tipoMotor}'.");
    }

    public void LigarCarro()
    {
        Console.WriteLine($"[Carro] Tentando ligar o {Modelo}...");
        _motor.Ligar(); // O carro delega a ação de ligar para o seu motor.
    }
    
    // Em C#, não controlamos a destruição de objetos diretamente (o Garbage Collector faz isso).
    // Mas, conceitualmente, quando a instância de 'Carro' for coletada pelo GC,
    // a sua referência para '_motor' também será perdida. Se não houver outras referências,
    // o objeto Motor também se tornará elegível para coleta. O ciclo de vida está atrelado.
}


// =================================================================================
// CLASSE PRINCIPAL PARA DEMONSTRAÇÃO
// =================================================================================
public class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("### INICIANDO AULA SOBRE RELACIONAMENTOS ENTRE CLASSES ###\n");

        // -------------------------------------------------------------------------
        // Demonstração de AGREGAÇÃO
        // -------------------------------------------------------------------------
        Console.WriteLine("======================= 1. AGREGAÇÃO =======================");
        Console.WriteLine("Cenário: Times e Jogadores. Jogadores existem independentemente dos times.\n");

        // 1. Criamos os jogadores PRIMEIRO. Eles existem por si só.
        Jogador jogadorA = new Jogador("Ronaldo");
        Jogador jogadorB = new Jogador("Zico");
        Jogador jogadorC = new Jogador("Pelé");

        Console.WriteLine("\n--> Neste momento, os jogadores existem, mas nenhum time foi formado.");

        // 2. Agora, criamos um time.
        Time timeBrasil = new Time("Seleção Brasileira 1982");

        // 3. Adicionamos os jogadores EXISTENTES ao time. Passamos a referência dos objetos.
        timeBrasil.AdicionarJogador(jogadorB);
        timeBrasil.AdicionarJogador(jogadorA);

        timeBrasil.ListarJogadores();

        // 4. Vamos criar outro time.
        Time timeFlamengo = new Time("Flamengo 1981");
        timeFlamengo.AdicionarJogador(jogadorB); // O mesmo jogador Zico pode ser associado a outro time!

        timeFlamengo.ListarJogadores();

        // 5. PONTO CRÍTICO DA AGREGAÇÃO:
        // O que acontece se o time "Seleção Brasileira 1982" for desfeito?
        Console.WriteLine("\n--> O time 'Seleção Brasileira 1982' será 'desfeito' (a variável sairá de escopo).");
        timeBrasil = null; // Simulando a "destruição" do objeto time.

        Console.WriteLine("\n--> Mesmo com o time desfeito, os jogadores ainda existem!");
        Console.WriteLine("Provando que os jogadores são independentes:");
        jogadorA.Info();
        jogadorB.Info();
        jogadorC.Info();
        Console.WriteLine("O jogador 'Pelé' nunca nem entrou em um time, provando sua independência.");

        // -------------------------------------------------------------------------
        // Demonstração de COMPOSIÇÃO
        // -------------------------------------------------------------------------
        Console.WriteLine("\n\n======================= 2. COMPOSIÇÃO =======================");
        Console.WriteLine("Cenário: Carro e Motor. O Motor é parte integral do Carro e não existe sem ele.\n");

        // 1. Criamos um carro. Note que NÃO criamos um "Motor" separadamente.
        // O motor é criado DENTRO do construtor do Carro.
        Carro meuCarro = new Carro("Fusca", "1.6 Boxer");

        // 2. Não temos acesso direto para criar ou manipular o motor de fora.
        // O carro gerencia seu próprio motor.
        // A linha abaixo daria erro se tentássemos: Motor m = new Motor(); meuCarro.motor = m;

        // 3. Usamos o carro, que por sua vez usa seu motor interno.
        meuCarro.LigarCarro();

        // 4. PONTO CRÍTICO DA COMPOSIÇÃO:
        // Se o carro for destruído, seu motor também se vai.
        // Não há como o motor do "Fusca" continuar existindo se o próprio Fusca não existe mais.
        Console.WriteLine("\n--> O 'Fusca' vai para o ferro-velho (a variável sairá de escopo).");
        meuCarro = null; // Simulando a "destruição" do objeto carro.

        Console.WriteLine("\n--> Neste ponto, a instância do Motor 1.6 Boxer que pertencia ao Fusca também se perdeu.");
        Console.WriteLine("--> Não há como acessar aquele motor específico, pois seu ciclo de vida estava atrelado ao do carro.");

        Console.WriteLine("\n\n### FIM DA DEMONSTRAÇÃO ###");
    }
}