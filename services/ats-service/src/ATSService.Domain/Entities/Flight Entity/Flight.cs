using ATSService.Domain.Common;
using ATSService.Domain.Enums;

namespace ATSService.Domain.Entity;

public class Flight : BaseEntity, IAggregateRoot
{
    public string FlightNumber { get; private set; }
    public string Airline { get; private set;}
    public string Origin { get; private set;}
    public string Destination { get; private set;}
    public datetime ScheduledArrival { get; private set; }
    public datetime ScheduledDeparture { get; private set; }
    public FlightStatus Status{ get; private set; }
    public string Gate {get; private set;}
    private Flight() {}
    public Flight(
        string flightNumber,
        string airline,
        string origin,
        datetime scheduledArrival,
        datetime scheduledDeparture,
        string Gate)
    {
        FlightNumber = flightNumber;
        Airline = airline;
            Origin = origin;
            ScheduledArrival = scheduledArrival;
            ScheduledDeparture = scheduledDeparture;
            Gate = Gate;
    }

}