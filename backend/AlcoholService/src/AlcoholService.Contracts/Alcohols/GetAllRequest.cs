using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AlcoholService.Contracts.Alcohols
{
    public record GetAllRequest(
        int? Page,
        int? Size);
}