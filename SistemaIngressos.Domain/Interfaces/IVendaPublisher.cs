using System;
using System.Collections.Generic;
using System.Text;

namespace SistemaIngressos.Domain.Interfaces;

public interface IVendaPublisher
{
    Task PublicarAsync<T>(T mensagem) where T : class;
}
