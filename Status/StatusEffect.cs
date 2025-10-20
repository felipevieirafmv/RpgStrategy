public abstract class StatusEffect
{
    public string Nome { get; set; }
    public int Duracao { get; set; }
    public int Intensidade { get; set; }

    public abstract void Aplicar(Personagem personagem);

    public StatusEffect(string nome, int duracao, int intensidade)
    {
        Nome = nome;
        Duracao = duracao;
        Intensidade = intensidade;
    }
}
