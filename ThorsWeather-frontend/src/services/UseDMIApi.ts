import { useQuery } from "@tanstack/react-query";
import { DMIParserArray } from "../parsers/DMIParser.ts";
import { HOST } from "../utils/Constants.ts";

export const DMIQueryKey = "DmiQueryKey";

const UseDmiApiFetch = () => {
  const url = `${HOST}/api/dmi`;
  return async () => {
    const res = await fetch(url);
    if (res.status === 200) {
      const json = await res.json();
      return DMIParserArray(json);
    }
  };
};

export const UseDmiApi = () => {
  const fetcher = UseDmiApiFetch();
  return useQuery({
    queryKey: [DMIQueryKey],
    queryFn: fetcher,
  });
};
