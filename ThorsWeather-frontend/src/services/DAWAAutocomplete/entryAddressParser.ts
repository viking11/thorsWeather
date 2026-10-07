export type EntryAddress = {
  text: string;
  adressRoadName: string;
  href: string;
  doorStatus: number | null;
  houseNumber: string;
  id: string;
  postalCode: string;
  postalName: string;
  status: number | null;
  xCoords: number | null;
  yCoords: number | null;
};

export const entryAddressParser = (json: any[]): EntryAddress[] => {
  if (!json.length) return [];

  return json.map((item: any) => {
    const entryAdress = item.adgangsadresse;

    return {
      text: item.tekst ?? "",
      adressRoadName: entryAdress.adresseringsvejnavn ?? "",
      href: entryAdress.href ?? "",
      doorStatus: entryAdress.darstatus ?? null,
      houseNumber: entryAdress.husnr ?? "",
      id: entryAdress.id ?? "",
      postalCode: entryAdress.postnr ?? "",
      postalName: entryAdress.postnrnavn ?? "",
      status: entryAdress.status ?? null,
      xCoords: entryAdress.x ?? null,
      yCoords: entryAdress.y ?? null,
    };
  });
};
