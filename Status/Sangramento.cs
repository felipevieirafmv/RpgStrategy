public class Sangramento : StatusEffect
{
    public Sangramento() : base("Sangramento", 3, 5) { }

    public override void Aplicar(Personagem personagem)
    {
        personagem.Vida -= Intensidade;
    }
}
