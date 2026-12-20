using System.Text.Json.Serialization;

namespace HectorBravo.Gadgets.EtihadFlights;

// ── Trips API (POST /ada-services/trip-store/web/v2/upcoming-trips) ──

public record TripsResponse(
    [property: JsonPropertyName("tripList")] List<Trip> TripList);

public record Trip(
    [property: JsonPropertyName("bookingId")] string BookingId,
    [property: JsonPropertyName("lastName")] string LastName,
    [property: JsonPropertyName("origin")] string Origin,
    [property: JsonPropertyName("originAirportCode")] string OriginAirportCode,
    [property: JsonPropertyName("destination")] string Destination,
    [property: JsonPropertyName("destinationAirportCode")] string DestinationAirportCode,
    [property: JsonPropertyName("onwardDate")] string OnwardDate,
    [property: JsonPropertyName("returnDate")] string? ReturnDate,
    [property: JsonPropertyName("staffFlag")] bool StaffFlag,
    [property: JsonPropertyName("isId90")] bool IsId90,
    [property: JsonPropertyName("isStandby")] bool IsStandby,
    [property: JsonPropertyName("segmentDetails")] List<Segment>? SegmentDetails,
    [property: JsonPropertyName("multiCitySegments")] List<MultiCitySegment>? MultiCitySegments,
    [property: JsonPropertyName("operatingAirlines")] List<string>? OperatingAirlines,
    [property: JsonPropertyName("flightId")] string? FlightId,
    [property: JsonPropertyName("encryptedData")] string EncryptedData);

public record Segment(
    [property: JsonPropertyName("origin")] string Origin,
    [property: JsonPropertyName("destination")] string Destination,
    [property: JsonPropertyName("departureDate")] string DepartureDate,
    [property: JsonPropertyName("isUpcoming")] bool IsUpcoming,
    [property: JsonPropertyName("fareFamily")] string FareFamily,
    [property: JsonPropertyName("operatingAirlineCode")] string? OperatingAirlineCode,
    [property: JsonPropertyName("marketingFlightNumber")] string? MarketingFlightNumber,
    [property: JsonPropertyName("legId")] string? LegId);

/// <summary>The trips API sometimes returns only multiCitySegments (segmentDetails null);
/// flight number/date come from trip.flightId ("EY-101-20261221").</summary>
public record MultiCitySegment(
    [property: JsonPropertyName("origin")] string Origin,
    [property: JsonPropertyName("destination")] string Destination,
    [property: JsonPropertyName("departureDate")] string DepartureDate,
    [property: JsonPropertyName("isActive")] bool IsActive,
    [property: JsonPropertyName("isUpcoming")] bool IsUpcoming,
    [property: JsonPropertyName("fareFamily")] string? FareFamily);

// ── Flight Load & Priority API ──

public record FlightLoadResponse(
    [property: JsonPropertyName("id")] string Id,
    [property: JsonPropertyName("load")] LoadData Load,
    [property: JsonPropertyName("boarding")] BoardingData Boarding);

public record LoadData(
    [property: JsonPropertyName("totalCounters")] Counters TotalCounters,
    [property: JsonPropertyName("cabinCounters")] List<CabinCounters> CabinCounters,
    [property: JsonPropertyName("aircraftEquipment")] AircraftEquipment? AircraftEquipment,
    [property: JsonPropertyName("legDCSStatuses")] DcsStatuses? LegDCSStatuses,
    [property: JsonPropertyName("departureDate")] string? DepartureDate,
    [property: JsonPropertyName("departureTime")] string? DepartureTime,
    [property: JsonPropertyName("arrivalDate")] string? ArrivalDate,
    [property: JsonPropertyName("arrivalTime")] string? ArrivalTime,
    [property: JsonPropertyName("originAirportCode")] string? OriginAirportCode,
    [property: JsonPropertyName("destinationAirportCode")] string? DestinationAirportCode,
    [property: JsonPropertyName("flightDesignator")] FlightDesignator? FlightDesignator);

public record FlightDesignator(
    [property: JsonPropertyName("carrierCode")] string? CarrierCode,
    [property: JsonPropertyName("flightNumber")] string? FlightNumber);

public record Counters(
    [property: JsonPropertyName("capacity")] string Capacity,
    [property: JsonPropertyName("availability")] string Availability,
    [property: JsonPropertyName("booked")] string Booked,
    [property: JsonPropertyName("accepted")] string Accepted,
    [property: JsonPropertyName("standby")] string? Standby = null,
    [property: JsonPropertyName("listed")] string? Listed = null);

public record CabinCounters(
    [property: JsonPropertyName("cabinName")] string CabinName,
    [property: JsonPropertyName("counters")] Counters Counters,
    [property: JsonPropertyName("cabinClassName")] string CabinClassName);

public record AircraftEquipment(
    [property: JsonPropertyName("aircraftType")] string AircraftType);

public record DcsStatuses(
    [property: JsonPropertyName("acceptanceStatus")] string AcceptanceStatus,
    [property: JsonPropertyName("generalStatus")] string GeneralStatus,
    [property: JsonPropertyName("boardingStatus")] string BoardingStatus);

public record BoardingData(
    [property: JsonPropertyName("economyOnloadList")] List<StaffEntry>? EconomyOnloadList,
    [property: JsonPropertyName("businessOnloadList")] List<StaffEntry>? BusinessOnloadList,
    [property: JsonPropertyName("firstOnloadList")] List<StaffEntry>? FirstOnloadList);

public record StaffEntry(
    [property: JsonPropertyName("firstName")] string FirstName,
    [property: JsonPropertyName("lastName")] string LastName,
    [property: JsonPropertyName("seat")] string Seat,
    [property: JsonPropertyName("status")] string Status,
    [property: JsonPropertyName("checkedIn")] string CheckedIn,
    [property: JsonPropertyName("priority")] int? Priority,
    [property: JsonPropertyName("isCurrentStaffTraveler")] bool IsCurrentStaffTraveler);

// ── Order API (POST /ada-services/bff-pnr-retrieval/service/gateway-orchestrator/v2/order) ──
// Supplies terminal, full times, aircraft model, cabin, duration per leg.

public record OrderResponse(
    [property: JsonPropertyName("recordLocator")] string? RecordLocator,
    [property: JsonPropertyName("segments")] List<OrderSegment>? Segments,
    [property: JsonPropertyName("mybCheckInTimer")] List<CheckInTimer>? CheckInTimers);

/// <summary>Per-segment check-in window state (order.mybCheckInTimer): labelKey drives the
/// manage-trip line — "checkin-closed-label" (closed), "within-window-label" (closes in X,
/// load/priority button offered), "timer-label" (opens in X).</summary>
public record CheckInTimer(
    [property: JsonPropertyName("days")] int Days,
    [property: JsonPropertyName("hours")] int Hours,
    [property: JsonPropertyName("mins")] int Mins,
    [property: JsonPropertyName("checkInLabelKey")] string? LabelKey,
    [property: JsonPropertyName("segmentId")] string? SegmentId,
    [property: JsonPropertyName("flightId")] string? FlightId);

public record OrderSegment(
    [property: JsonPropertyName("originAirportCode")] string OriginAirportCode,
    [property: JsonPropertyName("destinationAirportCode")] string DestinationAirportCode,
    [property: JsonPropertyName("departureDate")] string DepartureDate,
    [property: JsonPropertyName("legs")] List<OrderLeg>? Legs);

public record OrderLeg(
    [property: JsonPropertyName("id")] string Id,
    [property: JsonPropertyName("originAirportCode")] string OriginAirportCode,
    [property: JsonPropertyName("destinationAirportCode")] string DestinationAirportCode,
    [property: JsonPropertyName("originCityName")] string? OriginCityName,
    [property: JsonPropertyName("destinationCityName")] string? DestinationCityName,
    [property: JsonPropertyName("departureDate")] string? DepartureDate,
    [property: JsonPropertyName("arrivalDate")] string? ArrivalDate,
    [property: JsonPropertyName("departureTime")] string? DepartureTime,
    [property: JsonPropertyName("arrivalTime")] string? ArrivalTime,
    // Schedule change (delay): when the ORIGINAL/scheduled value differs from the current
    // Departure/Arrival(Time/Date) above, the original is shown struck through. Field naming
    // varies, so accept the common variants; all are null when there is no change.
    [property: JsonPropertyName("originalDepartureTime")] string? OriginalDepartureTime,
    [property: JsonPropertyName("originalArrivalTime")] string? OriginalArrivalTime,
    [property: JsonPropertyName("scheduledDepartureTime")] string? ScheduledDepartureTime,
    [property: JsonPropertyName("scheduledArrivalTime")] string? ScheduledArrivalTime,
    [property: JsonPropertyName("originalDepartureDate")] string? OriginalDepartureDate,
    [property: JsonPropertyName("originalArrivalDate")] string? OriginalArrivalDate,
    [property: JsonPropertyName("scheduledDepartureDate")] string? ScheduledDepartureDate,
    [property: JsonPropertyName("scheduledArrivalDate")] string? ScheduledArrivalDate,
    [property: JsonPropertyName("departureTerminal")] string? DepartureTerminal,
    [property: JsonPropertyName("arrivalTerminal")] string? ArrivalTerminal,
    [property: JsonPropertyName("checkedInFlag")] bool CheckedInFlag,
    [property: JsonPropertyName("flightDuration")] string? FlightDuration,
    [property: JsonPropertyName("operatingAirlineCode")] string? OperatingAirlineCode,
    [property: JsonPropertyName("operatingAirlineName")] string? OperatingAirlineName,
    [property: JsonPropertyName("marketingAirlineCode")] string? MarketingAirlineCode,
    [property: JsonPropertyName("marketingFlightNumber")] string? MarketingFlightNumber,
    [property: JsonPropertyName("cabinClassName")] string? CabinClassName,
    [property: JsonPropertyName("flightStatus")] string? FlightStatus,
    [property: JsonPropertyName("airCraftDetails")] AircraftDetails? AirCraftDetails,
    [property: JsonPropertyName("travelers")] List<LegTraveler>? Travelers);

public record LegTraveler(
    [property: JsonPropertyName("id")] string? Id,
    [property: JsonPropertyName("freeCheckedBaggageAllowance")] CheckedBaggage? FreeCheckedBaggageAllowance,
    [property: JsonPropertyName("freeCabinBaggageAllowance")] CabinBaggage? FreeCabinBaggageAllowance);

public record CheckedBaggage(
    [property: JsonPropertyName("type")] string? Type,
    [property: JsonPropertyName("weightUnit")] string? WeightUnit,
    [property: JsonPropertyName("quantity")] int? Quantity,
    [property: JsonPropertyName("pieces")] int? Pieces);

public record CabinBaggage(
    [property: JsonPropertyName("quantity")] string? Quantity,
    [property: JsonPropertyName("weight")] string? Weight);

public record AircraftDetails(
    [property: JsonPropertyName("make")] string? Make,
    [property: JsonPropertyName("model")] string? Model);

// ── Flight-status API (POST .../bff-flight-status/service/flight-status/v1/fetch-flight-status) ──
// Operational truth for the card: scheduled vs estimated times, strikeout flags, colours, gate, duration.
public record FlightStatusResponse(
    [property: JsonPropertyName("flightStatus")] List<FsJourney>? FlightStatus);
public record FsJourney(
    [property: JsonPropertyName("searchOrigin")] string? SearchOrigin,
    [property: JsonPropertyName("searchDestination")] string? SearchDestination,
    [property: JsonPropertyName("searchDate")] string? SearchDate,
    [property: JsonPropertyName("onds")] List<FsOnd>? Ond);
public record FsOnd([property: JsonPropertyName("flights")] List<FsFlight>? Flights);
public record FsFlight(
    [property: JsonPropertyName("carrier")] string? Carrier,
    [property: JsonPropertyName("flightNumber")] string? Number,
    [property: JsonPropertyName("flightStatus")] string? Status,
    [property: JsonPropertyName("statusType")] string? StatusType,
    [property: JsonPropertyName("equipment")] string? Equipment,
    [property: JsonPropertyName("duration")] string? Duration,
    [property: JsonPropertyName("departure")] FsTime? Departure,
    [property: JsonPropertyName("arrival")] FsTime? Arrival);
public record FsTime(
    [property: JsonPropertyName("scheduledDate")] string? ScheduledDate,
    [property: JsonPropertyName("scheduledTime")] string? ScheduledTime,
    [property: JsonPropertyName("estimatedDate")] string? EstimatedDate,
    [property: JsonPropertyName("estimatedTime")] string? EstimatedTime,
    [property: JsonPropertyName("actualDate")] string? ActualDate,
    [property: JsonPropertyName("actualTime")] string? ActualTime,
    [property: JsonPropertyName("terminal")] string? Terminal,
    [property: JsonPropertyName("gate")] string? Gate,
    [property: JsonPropertyName("timeDifference")] int? TimeDifference,
    [property: JsonPropertyName("strikeoutFlag")] bool StrikeoutFlag,
    [property: JsonPropertyName("strikeoutDateFlag")] bool StrikeoutDateFlag,
    [property: JsonPropertyName("scheduledDisplayFlag")] bool ScheduledDisplayFlag,
    [property: JsonPropertyName("updatedTimestampColor")] string? UpdatedTimestampColor,
    [property: JsonPropertyName("updatedTimestamp")] string? UpdatedTimestamp);

[JsonSerializable(typeof(TripsResponse))]
[JsonSerializable(typeof(FlightLoadResponse))]
[JsonSerializable(typeof(OrderResponse))]
[JsonSerializable(typeof(FlightStatusResponse))]
internal partial class ApiJsonContext : JsonSerializerContext;



