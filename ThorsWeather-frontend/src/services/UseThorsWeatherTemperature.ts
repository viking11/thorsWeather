import { useQuery } from "@tanstack/react-query";
import type { EntryAddress } from "./DAWAAutocomplete/entryAddressParser.ts";
import { HOST } from "../utils/Constants.ts";

export const WeatherQueryKey = "WeatherQueryKey";

export type ThorsWeatherTemperature = {
  value: number;
  observed: string;
};

const fetchThorsWeatherTemperature = async (
  longitude: number,
  latitude: number,
): Promise<ThorsWeatherTemperature> => {
  const params = new URLSearchParams({longitude: String(longitude), latitude: String(latitude)});
  const url = `${HOST}/api/weather/getWeatherDataForCoordinates?${params}`;
  const res = await fetch(url);
  // const url = `${HOST}/api/weather/getWeatherDataForCoordinates`;
  // const res = await fetch(url, {
  //   method: "GET",
  //   headers: {
  //     "Content-Type": "application/json",
  //   },
  //   body: JSON.stringify({ longitude, latitude }),
  // });

  if (!res.ok) {
    throw new Error(`Failed to fetch weather data: ${res.statusText}`);
  }

  return res.json();
};

export const useThorsWeatherTemperature = (
  selectedAddress: EntryAddress | null,
) => {
  return useQuery<ThorsWeatherTemperature>({
    queryKey: [WeatherQueryKey, selectedAddress?.id],
    queryFn: () => {
      if (
        !selectedAddress ||
        selectedAddress.xCoords == null ||
        selectedAddress.yCoords == null
      ) {
        throw new Error("No address selected");
      }
      return fetchThorsWeatherTemperature(
        selectedAddress.yCoords,
        selectedAddress.xCoords,
      );
    },
    enabled:
      selectedAddress !== null &&
      selectedAddress.xCoords !== null &&
      selectedAddress.yCoords !== null,
  });
};
