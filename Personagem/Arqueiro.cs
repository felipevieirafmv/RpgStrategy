public class Arqueiro : Personagem
{
    public Arqueiro(string nome) : base(nome, 90, 80, 8, 7, 15, new List<TipoArma> { TipoArma.Arco, TipoArma.Adaga }) { }
    public override void PassivaPorTurno() { }

    public override void RecebeDano(int dano)
    {
        if(new Random().Next(0, 100) > 25)
            Vida -= dano;
    }
}
