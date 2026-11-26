import { Card, CardContent, Typography, Box } from "@mui/material";
import ThermostatIcon from "@mui/icons-material/Thermostat";
import ScheduleIcon from "@mui/icons-material/Schedule";
import type { EntryAddress } from "../../services/DAWAAutocomplete/entryAddressParser.ts";
import { useThorsWeatherTemperature } from "../../services/UseThorsWeatherTemperature.ts";

type temperatureDisplayProps = {
  selectedAddress: EntryAddress | null;
};

export const TemperatureDisplay = ({
  selectedAddress,
}: temperatureDisplayProps) => {
  const { data, isLoading } = useThorsWeatherTemperature(selectedAddress);

  if (!selectedAddress || !data) return null;
  if (isLoading) return <p>Loading...</p>;

  return (
    <Card
      sx={{
        minWidth: "60%",
        borderRadius: 3,
        boxShadow: 4,
        justifySelf: "center",
      }}
    >
      <CardContent
        sx={{ display: "flex", flexDirection: "column", gap: 2, p: 3 }}
      >
        <Box
          sx={{
            display: "flex",
            alignItems: "center",
            justifyContent: "space-between",
          }}
        >
          <Box sx={{ display: "flex", alignItems: "center", gap: 1 }}>
            <ThermostatIcon sx={{ fontSize: 32, opacity: 0.9 }} />
            <Typography variant="h4" sx={{ fontWeight: 700 }}>
              {data.value}°C
            </Typography>
          </Box>
        </Box>

        <Box
          sx={{
            display: "flex",
            alignItems: "center",
            gap: 1,
            borderTop: "1px solid rgba(255,255,255,0.2)",
            pt: 1.5,
          }}
        >
          <ScheduleIcon sx={{ fontSize: 32, opacity: 0.7 }} />
          <Typography variant="body1" sx={{ opacity: 0.85 }}>
            Observed at: {getDate(data.observed)}
          </Typography>
        </Box>
      </CardContent>
    </Card>
  );
};

const getDate = (date: Date) => {
  if (isNaN(date.getTime())) return "No date available";
  return date.toLocaleString("da-DK", {
    year: "numeric",
    month: "2-digit",
    day: "2-digit",
    hour: "2-digit",
    minute: "2-digit",
  });
};
