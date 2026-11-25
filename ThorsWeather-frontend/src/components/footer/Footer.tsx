import { Box, Link, Typography } from "@mui/material";

export const Footer = () => {
  return (
    <Box
      component="footer"
      sx={{
        py: 3,
        textAlign: "center",
        borderTop: 1,
        borderColor: "divider",
      }}
    >
      <Typography variant="body2" color="text.secondary">
        created by: Kasper Andersen
      </Typography>
      <Typography variant="body2" color="text.secondary">
        Email:{" "}
        <Link href="mailto:kasperan94@gmail.com" color="inherit">
          kasperan94@gmail.com
        </Link>
      </Typography>
    </Box>
  );
};
