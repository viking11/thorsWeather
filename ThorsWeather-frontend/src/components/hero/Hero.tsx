import { Box, Typography } from "@mui/material";

export const Hero = () => {
  return (
    <Box
      component="header"
      sx={{
        bgcolor: "#000",
        width: "100%",
        py: 6,
        display: "flex",
        alignItems: "center",
        justifyContent: "center",
      }}
    >
      <Typography
        variant="h2"
        component="h1"
        sx={{ fontWeight: 700, color: "#fff" }}
      >
        ThorsWeather
      </Typography>
    </Box>
  );
};
