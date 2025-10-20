public class Queimadura : StatusEffect
{
    public Queimadura() : base("Queimadura", 2, 10) { }
    public override void Aplicar(Personagem personagem)
    {
        personagem.Vida -= Intensidade;
    }
}
