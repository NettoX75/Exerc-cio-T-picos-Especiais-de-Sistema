using System;
using System.Collections.Generic;
using System.Linq;

class Usuario{
    public string NomeUsuario{ get; set; }
    public string Senha{ get; set; }

    public List<Blacklist> AlvosMonitorados{ get; private set; }

    public Usuario(string nome, string senha){
        NomeUsuario = nome;
        Senha = senha;
        AlvosMonitorados = new List<Blacklist>();
    }
}

class Blacklist{
    public int Id{ get; set; }
    public string Nome{ get; set; }
    public string Apelido{ get; set; }
    public string Marca{ get; set; }
    public string Modelo{ get; set; }
    public string Especialidade{ get; set; }
    public double Bounty{ get; set; }
    public string Bio{ get; set; }

    public void ExibirDetalhes(){
        Console.WriteLine("\n================================");
        Console.WriteLine($"RANKING: {Id} | APELIDO: {Apelido}");
        Console.WriteLine($"PILOTO: {Nome}");
        Console.WriteLine($"CARRO: {Marca} {Modelo}");
        Console.WriteLine($"RECOMPENSA: {Bounty:N3}");
        Console.WriteLine($"ESPECIALIDADE: {Especialidade}");
        Console.WriteLine($"BIO: {Bio}");
        Console.WriteLine("================================\n");
    }
}

class Program{
    static void Main(string[] args){
        Usuario sargentoCross = new Usuario("CROSS", "RPD");

        CarregarDadosSistema(sargentoCross);

        Console.WriteLine("SISTEMA DE MONITORAMENTO DA POLÍCIA DE ROCKPORT");
        Console.Write("USUÁRIO: ");
        string login = Console.ReadLine();
        Console.Write("SENHA: ");
        string pass = Console.ReadLine();

        if(login.ToUpper() == sargentoCross.NomeUsuario && pass.ToUpper() == sargentoCross.Senha){
            Console.WriteLine($"\nACESSO CONCEDIDO, SARGENTO {sargentoCross.NomeUsuario}.\n");
            MenuPolicia(sargentoCross);
        }else{
            Console.WriteLine("\nACESSO NEGADO. SISTEMA BLOQUEADO.");
        }
    }

    static void MenuPolicia(Usuario usuarioLogado){
        int opcao = 0;

        while(opcao != 4){
            Console.WriteLine($"--- BANCO DE DADOS DE {usuarioLogado.NomeUsuario} ---");
            Console.WriteLine("1 - Listar Procurados (Resumo)");
            Console.WriteLine("2 - Buscar por Ranking");
            Console.WriteLine("3 - Buscar por Apelido");
            Console.WriteLine("4 - Logoff");
            Console.Write("SELECIONE UMA OPÇÃO: ");

            if(!int.TryParse(Console.ReadLine(), out opcao)) continue;
            switch(opcao){
                case 1:
                    foreach(var b in usuarioLogado.AlvosMonitorados) 
                        Console.WriteLine($"#{b.Id} - {b.Apelido} ({b.Modelo})");
                    break;
                case 2:
                    Console.Write("DIGITE O RANKING (1-15): ");
                    int idBusca=int.Parse(Console.ReadLine());
                    var pilotoId=usuarioLogado.AlvosMonitorados.FirstOrDefault(b=>b.Id==idBusca);
                    if(pilotoId!=null) pilotoId.ExibirDetalhes();
                    else Console.WriteLine("PILOTO NÃO ENCONTRADO.");
                    break;
                case 3:
                    Console.Write("DIGITE O APELIDO: ");
                    string apelidoBusca=Console.ReadLine();
                    var pilotoAp=usuarioLogado.AlvosMonitorados.FirstOrDefault(b=>b.Apelido.Equals(apelidoBusca,StringComparison.OrdinalIgnoreCase));
                    if(pilotoAp!=null) pilotoAp.ExibirDetalhes();
                    else Console.WriteLine("ALVO NÃO IDENTIFICADO.");
                    break;
            }
        }
    }

    static List<Blacklist> CarregarDados(){
        return new List<Blacklist>{
        blacklist.Add(new Blacklist(){Id = 15, Nome = "Ho Seun", Apelido = "Sonny", Marca = "VolksWagen", Modelo = "Golf GTi", Bounty = 20.000, Especialidade = "Circuito", Bio = "This here is Sonny. He's dumped a whole lot of cash into his car. That ride is worked so don't be fooled, it's a rocket. He does anything he can to get a hold of parts before they hit the streets."}),
        blacklist.Add(new Blacklist(){Id = 14, Nome = "Vince Kilic", Apelido = "Taz", Marca = "Lexus", Modelo = "IS 300", Bounty = 20.000, Especialidade = "Sprint", Bio = "This crazy fool is a major heat score. Blacklist gave him the name 'Taz'. He hates cops and they hate him. Watch yourself around this guy. He prowls the streets of Rosewood looking for newbies."}),
        blacklist.Add(new Blacklist(){Id = 13, Nome = "Victor Vasquez", Apelido = "Vic", Marca = "Toyota", Modelo = "Supra SRZ", Bounty = 100.000, Especialidade = "Pursuit Length", Bio = "This dude's been holding it down in the #13 slot for a while now. He can't break out of his rut and no one can run him out. He's slack and dangerous but knows how to handle his ride. He'll smoke you if he gets a chance."}),
        blacklist.Add(new Blacklist(){Id = 12, Nome = "Isabel Diaz", Apelido = "Izzy", Marca = "Mazda", Modelo = "RX-8 (S3PO)", Bounty = 180.000, Especialidade = "Lap Knockout", Bio = "Izzy is definitely a chick you don't want to mess with. She knows everything there is about cars, on and off the road. She's got her ride wired tight. She comes from a long line of race fanatics. Everybody she runs with is either a cousin, friend or uncle. They all stick close so don't get on her bad side."}),
        blacklist.Add(new Blacklist(){Id = 11, Nome = "Lou Park", Apelido = "Big Lou", Marca = "Mitsubishi", Modelo = "Eclipse GT", Bounty = 300.000, Especialidade = "Tollbooth Time Trials", Bio = "This slab of a Korean muscle considers himself a real ladies man. He's all show. Rumor has it; he panics around the cops and bails on races the first chance he gets. Along with that they say he has problems working the clutch so he's slow off the line. I wouldn't count on it if I was you."}),
        blacklist.Add(new Blacklist(){Id = 10, Nome = "Karl Smith", Apelido = "Baron", Marca = "Porsche", Modelo = "Cayman S", Bounty = 500.000, Especialidade = "Infrações", Bio = "This flake calls himself 'Baron.' He's a rich guy from the coast. He thinks garage custom is an excuse for being broke. As far as he's concerned, 'if it's not brand, it's nothing.' Go show 'im what home-grown rides can do."}),
        blacklist.Add(new Blacklist(){Id = 9, Nome = "Eugene James", Apelido = "Earl", Marca = "Mitsubishi", Modelo = "Lancer Evolution VIII", Bounty = 790.000, Especialidade = "Sprint", Bio = "This guy hails from the lower east side of Rockport City but now rides on the coast. He’s a big fan of imports and goes out of his way to take on the big blocks."}),
        blacklist.Add(new Blacklist(){Id = 8, Nome = "Jade Barrett", Apelido = "Jewels", Marca = "Ford", Modelo = "Mustang GT", Bounty = 1.180000, Especialidade = "Drag Races", Bio = "This sweet thing goes by the name Jewels. She's all about big block and muscle. She's got a lot of mileage under her wheels so don't be temped to do anything stupid. She's got some serious power under the hood."}),
        blacklist.Add(new Blacklist(){Id = 7, Nome = "Kira Nakazato", Apelido = "Kamizake", Marca = "Mercedes-Benz", Modelo = "CLK 500", Bounty = 1.680000, Especialidade = "Custo ao Estado", Bio = "Kaze is crazy. What she can't conquer with skills, she demolishes with speed. Don't let her sweet looks fool ya. She'll thrash anything she sees, including you. She's not afraid to ding her ride to put you out of commission."}),
        blacklist.Add(new Blacklist(){Id = 6, Nome = "Hector Domingo", Apelido = "Ming", Marca = "Lamborghini", Modelo = "Gallardo", Bounty = 2.300000, Especialidade = "Photo Tickets", Bio = "This here is Ming. He prides himself on keeping his ride looking stock. He’s fast and shreds radar traps everywhere he can. He’s the straight goods. Word is he got his ride from some rich cat who talked when he should have been listening. Don’t take 'im on until you’re ready."}),
        blacklist.Add(new Blacklist(){Id = 5, Nome = "Wes Allen", Apelido = "Webster", Marca = "Chevrolet", Modelo = "Corvette C6", Bounty = 3.050000, Especialidade = "Evasão", Bio = "Webster’s always talking about rides, performance, racers, blah, blah, blah. Won’t shut up. He’s got some crazy idea that he’s gonna make it big. When he ain’t street racing, he’s hanging out at shops. His ride is tuned to the max. Apparently the interior is stripped of everything that isn’t related to speed."}),
        blacklist.Add(new Blacklist(){Id = 4, Nome = "Joe Vega", Apelido = "J.V.", Marca = "Dodge", Modelo = "Viper SRT-10", Bounty = 4.050000, Especialidade = "Speedtrap", Bio = "I don't know how JV does it, man. His nights are spent in the clubs and days on the streets. This guy's got a lot of street rep. Cops hate him and racers want to be like him. His flash green Dodge Viper has cops swarming around it all the time."}),
        blacklist.Add(new Blacklist(){Id = 3, Nome = "Ronald McCrea", Apelido = "Ronnie", Marca = "Aston Martin", Modelo = "DB9", Bounty = 5.550000, Especialidade = "Imobilizar Polícia", Bio = "You know Ronnie. He’s one of those rich freaks who thinks he’s ghetto. He definitely ain’t from around the way. Got his car as a graduation gift from his parents. Don’t be fooled though, the guy knows how to drive. He’s been to every race school you can think of."}),
        blacklist.Add(new Blacklist(){Id = 2, Nome = "Toru Sato", Apelido = "Bull", Marca = "Mercedes-Benz", Modelo = "SLR McLaren", Bounty = 7.550000, Especialidade = "Sprint", Bio = "If it weren't for Razor, Toru would still be hangin' around at the docks dreamin' of the Blacklist. This fool thinks he's got a sleeper, calls it reverse psychology. The only thing stock on his ride is the paint. Toru likes to keep his car mint so give him a bump when you can."}),
        blacklist.Add(new Blacklist(){Id = 1, Nome = "Clarence Callahan", Apelido = "Razor", Marca = "BMW", Modelo = "M3 GT-R (E46)", Bounty = 10.000000000, Especialidade = "Tudo", Bio = "Razor rocketed to the top of the blacklist using your ride. Now he's holding it down and rolling the streets like he owns them. He'll do anything he can to give himself an edge. That includes messin' with your head. Remember, you can't trust anything he says."}),
        };
    }
}