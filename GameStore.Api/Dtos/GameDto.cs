namespace GameStore.api.Dtos;

public record GameDto(
  int Id,
  string Name,
  string Ganra,
  decimal  Price,
  DateOnly RelaceDate
);