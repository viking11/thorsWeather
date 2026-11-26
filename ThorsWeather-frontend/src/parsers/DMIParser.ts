export type DMIData = {
  type: string;
  id: string;
  geometry: {
    type: string;
    coordinates: number[];
  };
  properties: {
    observed: Date;
    parameterId: string;
    stationId: string;
    value: number;
  };
};

export const DMIParserArray = (json: any[]): DMIData[] => {
  return json.map((item) => ({
    type: item.type,
    id: item.id,
    geometry: {
      type: item.geometry.type,
      coordinates: item.geometry.coordinates,
    },
    properties: {
      observed: new Date(item.properties.observed),
      parameterId: item.properties.parameterId,
      stationId: item.properties.stationId,
      value: item.properties.value,
    },
  }));
};
