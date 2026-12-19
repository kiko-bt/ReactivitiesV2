import Group from '@mui/icons-material/Group';
import {
  Box,
  AppBar,
  Toolbar,
  Container,
  MenuItem,
  MenuList,
  Typography,
  Button,
} from '@mui/material';

const medium = '@media (max-width:1032px)';
const small = '@media (max-width:480px)';

const linkSx = {
  fontSize: '1.2rem',
  textTransform: 'uppercase',
  fontWeight: 'bold',
  [medium]: { fontSize: '1rem', px: 1.5 },
  [small]: { fontSize: '0.85rem', px: 1.5 },
} as const;

type Props = {
  openForm: () => void;
};

export default function NavBar({ openForm }: Props) {
  return (
    <Box sx={{ flexGrow: 1 }}>
      <AppBar
        position="static"
        sx={{
          backgroundImage:
            'linear-gradient(135deg, #182a73 0%, #218aae 69%, #20a7ac 89%)',
        }}
      >
        <Container
          maxWidth="xl"
          sx={{ [medium]: { px: 2 }, [small]: { px: 1 } }}
        >
          <Toolbar
            sx={{
              display: 'flex',
              justifyContent: 'space-between',
              [small]: { flexWrap: 'wrap', py: 1 },
            }}
          >
            <MenuList sx={{ [small]: { py: 0 } }}>
              <MenuItem
                sx={{
                  display: 'flex',
                  gap: 2,
                  [medium]: { gap: 1.5 },
                  [small]: { gap: 1, px: 1 },
                }}
              >
                <Group fontSize="large" />
                <Typography
                  variant="h4"
                  sx={{
                    fontWeight: 'bold',
                    [medium]: { fontSize: '2rem' },
                    [small]: { fontSize: '1.5rem' },
                  }}
                >
                  Reactivities
                </Typography>
              </MenuItem>
            </MenuList>
            <MenuList
              sx={{
                display: 'flex',
                [small]: {
                  order: 3,
                  width: '100%',
                  justifyContent: 'center',
                  py: 0,
                },
              }}
            >
              <MenuItem sx={linkSx}>Activities</MenuItem>
              <MenuItem sx={linkSx}>About</MenuItem>
              <MenuItem sx={linkSx}>Contact</MenuItem>
            </MenuList>
            <Button
              size="large"
              variant="contained"
              color="warning"
              sx={{
                [medium]: { fontSize: '0.8rem' },
                [small]: { fontSize: '0.75rem', px: 1.5, py: 0.5 },
              }}
              onClick={openForm}
            >
              Create activity
            </Button>
          </Toolbar>
        </Container>
      </AppBar>
    </Box>
  );
}
