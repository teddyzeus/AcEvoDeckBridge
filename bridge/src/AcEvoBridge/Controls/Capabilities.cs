using AcEvoBridge.Telemetry;

namespace AcEvoBridge.Controls;

internal enum Availability
{
    Adjustable,
    Fixed,
    Absent,
    Unknown,
}

/// <summary>État d'un contrôle sur la voiture en cours. Value : double, bool ou null.</summary>
internal sealed record ControlState(Availability Availability, object? Value, double? Min, double? Max, string? Text)
{
    public static readonly ControlState None = new(Availability.Unknown, null, null, null, null);

    /// <summary>Valeur comparable : 0 ou 1 pour une bascule ; null si l'état n'est pas lisible.</summary>
    public double? Number => Value switch { double d => d, bool b => b ? 1 : 0, _ => null };
}

/// <summary>Les trois états d'une fonction selon la voiture.</summary>
internal static class Capabilities
{
    public static ControlState StateOf(ControlDef control, GameFrame frame)
    {
        if (frame.Car is null || control.Field is null || !frame.Readings.TryGetValue(control.Field, out var reading))
        {
            return ControlState.None;
        }

        var availability = control.Rule switch
        {
            Rule.Always => Availability.Adjustable,
            Rule.Ers => frame.Car.HasErs ? Availability.Adjustable : Availability.Absent,
            Rule.Instrument => reading.Max > 0 ? Availability.Adjustable : Availability.Absent,
            Rule.Setting when reading.Modifiable => Availability.Adjustable,
            Rule.Setting when reading.Value != 0 || reading.Max != 0 => Availability.Fixed,
            Rule.Setting => Availability.Absent,
            _ => Availability.Unknown,
        };
        if (availability == Availability.Absent)
        {
            return new ControlState(availability, null, null, null, null);
        }

        if (!control.HasTwoKeys)
        {
            return new ControlState(availability, reading.Value != 0, null, null, null);
        }

        var bounded = (reading.Min != 0 || reading.Max != 0) && reading.Min <= reading.Max;
        return new ControlState(
            availability, reading.Value, bounded ? reading.Min : null, bounded ? reading.Max : null,
            control.Id == "performanceMode" ? frame.PerformanceModeName : null);
    }
}
