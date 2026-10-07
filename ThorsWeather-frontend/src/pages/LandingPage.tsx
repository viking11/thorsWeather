import { Box } from "@mui/material";
import { useState } from "react";
import type { EntryAddress } from "../services/DAWAAutocomplete/entryAddressParser.ts";
import { AddressSearch } from "../components/addressSearch/AddressSearch.tsx";
import { LeafletMap } from "../components/leafletMap/LeafletMap.tsx";

export const LandingPage = () => {
  const [selectedAddress, setSelectedAddress] = useState<EntryAddress | null>(
    null,
  );

  console.log(selectedAddress);

  return (
    <Box sx={{ display: "flex", marginTop: 10 }}>
      <Box sx={{ width: "25%", marginRight: 2 }}>
        <AddressSearch setSelectedAddress={setSelectedAddress} />
      </Box>
      <LeafletMap selectedAddress={selectedAddress} />
    </Box>
  );
};
