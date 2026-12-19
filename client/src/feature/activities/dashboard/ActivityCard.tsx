import {
  Box,
  Button,
  CardActions,
  CardContent,
  Chip,
  Typography,
} from '@mui/material';
import Card from '@mui/material/Card';
import { useActivities } from '../../../lib/hooks/useActivities';

type Props = {
  activity: Activity;
  selectActivity: (id: string) => void;
};

export default function ActivityCard({ activity, selectActivity }: Props) {
  const { deleteActivity } = useActivities();

  return (
    <Card sx={{ borderRadius: 3 }}>
      <CardContent>
        <Typography variant="h5">{activity.title}</Typography>
        <Typography sx={{ color: 'text.secondary', mb: 1 }}>
          {activity.date}
        </Typography>
        <Typography variant="body2">{activity.description}</Typography>
        <Typography variant="subtitle1">
          {activity.city} / {activity.venue}
        </Typography>
      </CardContent>
      <CardActions
        sx={{ display: 'flex', justifyContent: 'space-between', pb: 2 }}
      >
        <Chip label={activity.category} variant="outlined" />
        <Box sx={{ display: 'flex', gap: 1 }}>
          <Button
            size="medium"
            variant="contained"
            onClick={() => selectActivity(activity.id)}
          >
            View
          </Button>
          <Button
            size="medium"
            variant="contained"
            color="error"
            loading={deleteActivity.isPending}
            onClick={() => deleteActivity.mutate(activity.id)}
          >
            Delete
          </Button>
        </Box>
      </CardActions>
    </Card>
  );
}
