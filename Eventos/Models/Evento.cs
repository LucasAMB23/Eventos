using System;
using System.Collections.Generic;
using System.Text;

namespace Eventos.Models
{
    internal class Evento
    {
        public string nomeEvento { get; set; }
        public DateTime DataInicio { get; set; }
        public DateTime DataTermino { get; set; }
        public int QntParticipante { get; set; }
        public double CustoParticipante { get; set; }
        public string Local {  get; set; }

        public TimeSpan Duracao => DataTermino - DataInicio;

        public int DuracaoFinal => Duracao.Days;

        public double ValorTotal => QntParticipante * DuracaoFinal;
    }
}
