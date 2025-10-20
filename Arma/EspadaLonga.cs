public class EspadaLonga : IArma
{
    public string Nome => "Espada Longa";
    public int Dano => 15;
    public int CustoMana => 0;
    public TipoArma Tipo => TipoArma.Espada;

    public void Atacar(Personagem atacante, List<Personagem> alvos)
    {
        if(atacante.Forca < 10)
            throw new Exception("Força insuficiente para usar esta arma");

        if(alvos.Count > 1)
            throw new Exception("Espada Longa não pode atacar mais de um alvo");

        foreach (var alvo in alvos)
        {
            int danoFinal = CalcularDanoCritico();
            alvo.Vida -= danoFinal;
            if(new Random().Next(0, 100) < 30)
                alvo.AdicionarStatusEffect(new Sangramento());
        }
    }
    
    public int CalcularDanoCritico()
    {
        // 10% chance de crítico com dano 1.5x
        if(new Random().Next(0, 100) < 10)
            return (int)(Dano * 1.5);
        return Dano;
    }
}
