import cv2
import numpy as np
from pylsl import StreamInlet, resolve_stream

# Find EEG stream
print("Looking for an EEG stream...")
streams = resolve_stream('type', 'EEG')
inlet = StreamInlet(streams[0])

# Start webcam
cap = cv2.VideoCapture(0)

while True:
    ret, frame = cap.read()
    if not ret:
        break

    # Pull EEG sample
    sample, timestamp = inlet.pull_sample(timeout=0.0)
    if sample:
        # Simulate EEG value (e.g., average of first 4 channels)
        eeg_value = np.mean(sample[:4])

        # Map EEG value to color
        intensity = int(np.clip((eeg_value + 100) * 2, 0, 255))
        color = (intensity, 0, 255 - intensity)

        # Draw AR-style rectangle
        cv2.rectangle(frame, (50, 50), (300, 150), color, -1)
        cv2.putText(frame, f"EEG: {eeg_value:.2f}", (60, 120),
                    cv2.FONT_HERSHEY_SIMPLEX, 0.9, (255, 255, 255), 2)

    # Display the frame
    cv2.imshow('EEG AR Overlay', frame)
    if cv2.waitKey(1) & 0xFF == ord('q'):
        break

cap.release()
cv2.destroyAllWindows()
