string nomeAluno = "Carol";
int notaGeral = 85;
double mediaExigida = 70.0;

const int CARGA_HORARIA = 60;
double notaDouble = Convert.ToDouble(notaGeral);

Console.WriteLine($"Exibir nome do aluno : {nomeAluno}, Exibir nota do aluno : {notaGeral}");
Console.ReadLine();

void ExibirCargaHoraria()
{
    Console.WriteLine($"Exibir a constante : {CARGA_HORARIA}");
}

string ObterStatusPadrao()
{
    return "Em Progresso";
}

bool VerificarAprovacao(int nota, double media)
{
    if (nota >= media)
    {
        return true;
    }
    else
    {
        return false; 
    }
}

bool aprovado = VerificarAprovacao(notaGeral, mediaExigida); //chamando metodo

void ImprimirResultado(bool aprovado)
{
    if (aprovado)
    {
       Console.WriteLine("Aprovado");
    }
    else
    {
        Console.WriteLine("Reprovado");
    }
}

if (notaGeral > 80 && aprovado) ;

void AnalisarNota(int nota)
{

}







