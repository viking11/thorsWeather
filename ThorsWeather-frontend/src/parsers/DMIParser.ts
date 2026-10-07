export type DMIData = {
  observed: string;
  parameterId: string;
  stationId: string;
  value: number;
};

export const DMIParserArray = (json: any[]): DMIData[] => {
  return json.map((item) => ({
    observed: item.observed, // TODO: Needs to be parsed to a date.
    parameterId: item.parameterId,
    stationId: item.stationId,
    value: item.value,
  }));
};
