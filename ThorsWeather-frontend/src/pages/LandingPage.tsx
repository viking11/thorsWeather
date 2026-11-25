import { Box } from "@mui/material";
import { useState } from "react";
import type { EntryAddress } from "../services/DAWAAutocomplete/entryAddressParser.ts";
import { AddressSearch } from "../components/addressSearch/AddressSearch.tsx";
import { LeafletMap } from "../components/leafletMap/LeafletMap.tsx";
import { TemperatureDisplay } from "../components/temperatureDisplay/TemperatureDisplay.tsx";

export const LandingPage = () => {
  const [selectedAddress, setSelectedAddress] = useState<EntryAddress | null>(
    null,
  );

  console.log("selectedAddress: ", selectedAddress);

  return (
    <Box
      sx={{
        display: "flex",
        justifyContent: "center",
        alignItems: "flex-start",
        gap: 2,
        width: "100%",
        maxWidth: 1200,
        mx: "auto",
        mt: 4,
        px: 2,
      }}
    >
      <Box sx={{ width: "30%" }}>
        <AddressSearch setSelectedAddress={setSelectedAddress} />
        <Box
          sx={{
            display: "flex",
            mt: 3,
            height: "100%",
            alignItems: "center",
            justifyContent: "center",
          }}
        >
          <TemperatureDisplay selectedAddress={selectedAddress} />
        </Box>
      </Box>
      <LeafletMap selectedAddress={selectedAddress} />
    </Box>
  );
};
