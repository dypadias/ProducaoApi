namespace ProducaoApi.Models;

public class LeituraTemperatura
{
    public int Id { get; set; }
    public float Valor { get; set; }
    public DateTime HorarioLeitura { get; set; }
}