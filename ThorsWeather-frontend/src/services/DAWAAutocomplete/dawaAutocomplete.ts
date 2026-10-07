import { DAWA_HOST } from "../../utils/Constants.ts";
import { entryAddressParser } from "./entryAddressParser.ts";

export const dawaAutocompleteFetch = async (
  query: string,
  postalCode?: string,
  houseNumber?: string,
) => {
  const url = new URL("/dawa/adgangsadresser/autocomplete", DAWA_HOST);
  url.searchParams.set("q", query);

  if (postalCode) url.searchParams.set("postnr", postalCode);
  if (houseNumber) url.searchParams.set("husnr", houseNumber);

  const token = import.meta.env.VITE_DANSK_ADRESSE_API_DEV_KEY;

  const res = await fetch(url, {
    headers: {
      Authorization: `Bearer ${token}`,
    },
  });

  const dataJson = await res.json();
  return entryAddressParser(dataJson);
};
