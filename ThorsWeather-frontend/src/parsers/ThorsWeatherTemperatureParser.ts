export type ThorsWeatherTemperature = {
  value: number;
  observed: Date;
};

export const ThorsWeatherTemperatureParser = (
  json: any,
): ThorsWeatherTemperature => {
  return {
    value: json.value,
    observed: new Date(json.observed),
  };
};
