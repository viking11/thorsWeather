import { Autocomplete, TextField } from "@mui/material";
import type { EntryAddress } from "../../services/DAWAAutocomplete/entryAddressParser.ts";
import { useEffect, useState } from "react";
import * as React from "react";
import { dawaAutocompleteFetch } from "../../services/DAWAAutocomplete/dawaAutocomplete.ts";

type AddressSearchProps = {
  setSelectedAddress: React.Dispatch<React.SetStateAction<null | EntryAddress>>;
};

export const AddressSearch = ({ setSelectedAddress }: AddressSearchProps) => {
  const [searchQuery, setSearchQuery] = useState("");
  const [searchQueryData, setSearchQueryData] = useState<EntryAddress[]>([]);

  console.log("parsed data", searchQueryData);

  useEffect(() => {
    const debounce = setTimeout(async () => {
      if (searchQuery !== "") {
        console.log(searchQuery);
        const splitQuery = searchQuery.split(" ");
        const query = splitQuery[0].trim();
        const postalCode = splitQuery[2]?.trim();
        const houseNumber = splitQuery[1]?.split(",")[0].trim();

        const data = await dawaAutocompleteFetch(
          query,
          postalCode,
          houseNumber,
        );
        setSearchQueryData(data);
      }
    }, 2000);

    return () => clearTimeout(debounce);
  }, [searchQuery]);

  return (
    <Autocomplete
      freeSolo
      disableClearable
      resetHighlightOnMouseLeave
      options={searchQueryData}
      getOptionLabel={(option) =>
        typeof option === "string" ? option : option.text
      }
      onChange={(_, value) =>
        setSelectedAddress(typeof value === "string" ? null : value)
      }
      renderInput={(params) => (
        <TextField
          {...params}
          label="Search Location"
          onChange={(e) => setSearchQuery(e.target.value)}
        />
      )}
    />
  );
};
