import { useQuery } from "@tanstack/react-query";
import type { EntryAddress } from "./DAWAAutocomplete/entryAddressParser.ts";
import { HOST } from "../utils/Constants.ts";
import {
  ThorsWeatherTemperatureParser,
  type ThorsWeatherTemperature,
} from "../parsers/ThorsWeatherTemperatureParser.ts";

export const WeatherQueryKey = "WeatherQueryKey";

const fetchThorsWeatherTemperature = async (
  lat: number,
  lng: number,
): Promise<ThorsWeatherTemperature> => {
  const params = new URLSearchParams({ lat: String(lat), lng: String(lng) });
  const url = `${HOST}/api/weather/getWeatherDataForCoordinates?${params}`;
  const res = await fetch(url);

  if (!res.ok) {
    throw new Error(`Failed to fetch weather data: ${res.statusText}`);
  }

  const json = await res.json();
  return ThorsWeatherTemperatureParser(json);
};

export const useThorsWeatherTemperature = (
  selectedAddress: EntryAddress | null,
) => {
  return useQuery<ThorsWeatherTemperature>({
    queryKey: [WeatherQueryKey, selectedAddress?.id],
    queryFn: () => {
      if (
        !selectedAddress ||
        selectedAddress.lat == null ||
        selectedAddress.lng == null
      ) {
        throw new Error("No address selected");
      }
      return fetchThorsWeatherTemperature(
        selectedAddress.lat,
        selectedAddress.lng,
      );
    },
    enabled:
      selectedAddress !== null &&
      selectedAddress.lat !== null &&
      selectedAddress.lng !== null,
  });
};
