public class MachadoGuerra : IArma
{
    public string Nome => "Machado de Guerra";
    public int Dano => 18;
    public int CustoMana => 5;
    public TipoArma Tipo => TipoArma.Machado;

    public void Atacar(Personagem atacante, List<Personagem> alvos)
    {
        if(atacante.Forca < 15)
            throw new Exception("Força insuficiente para usar esta arma");
            
        if(atacante.Mana < CustoMana)
            throw new Exception("Mana insuficiente para usar esta arma");

        if(alvos.Count > 1)
            throw new Exception("Machado de Guerra não pode atacar mais de um alvo");

        atacante.Mana -= CustoMana;
        foreach (var alvo in alvos)
        {
            int danoFinal = CalcularDanoCritico();
            alvo.Vida -= danoFinal;
            if(new Random().Next(0, 100) < 25)
                alvo.AdicionarStatusEffect(new Atordoado());
        }
    }
    
    public int CalcularDanoCritico()
    {
        if(new Random().Next(0, 100) < 5)
            return (int)(Dano * 2.5);
        return Dano;
    }
}
