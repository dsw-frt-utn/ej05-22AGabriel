using System;
using System.Collections.Generic;
using System.Text;

namespace Dsw2026Ej5.Domain;

public class VehiculoCombustible: Vehiculo
{
    private double kilometrosPorLitro;
    private double litrosExtra;
    private int anio;

    public VehiculoCombustible(string patente, string marca, string modelo, int anio, double capacidadCarga, 
        Sucursal sucursal, double kilometrosPorLitro, double litrosExtra) : base(VehiculoTipo.Combustible, patente, marca, modelo, anio, capacidadCarga, sucursal)
    {
        this.anio = anio;
        this.kilometrosPorLitro = kilometrosPorLitro;
        this.litrosExtra = litrosExtra;
    }

    public double GetKilometrosPorLitro()
    {
        return kilometrosPorLitro;
    }

    public int GetAnio()
    {
        return anio;
    }

    public double GetLitrosExtra()
    {
        return litrosExtra;
    }

    public override double CalcularConsumo(double kilometros)
    {
        int anioActual = DateTime.Now.Year;
        int antiguedad = anioActual - anio;

        double consumoInicial = kilometros / kilometrosPorLitro;
        double extra = 0;

        if (antiguedad > 5) {
            extra = (kilometros / kilometrosPorLitro) + extra; 
        }

        return consumoInicial + extra;
    }
}
