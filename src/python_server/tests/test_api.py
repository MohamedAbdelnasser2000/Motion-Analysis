import pytest
import sys
import os

# أضف مسار السيرفر للتعرف على main
sys.path.append(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))

from fastapi.testclient import TestClient
from main import app
from session_manager import session_manager
import time

client = TestClient(app)

def test_health_check():
    response = client.get("/health")
    assert response.status_code == 200
    assert response.json()["status"] == "ok"
    assert "active_sessions" in response.json()

def test_start_session():
    response = client.post("/session/start", json={
        "session_id": 9999,
        "reference_ranges": {
            "KneeLeft": {"min": 100, "max": 150}
        }
    })
    assert response.status_code == 200
    assert response.json()["status"] == "session_started"
    assert session_manager.get_session(9999) is not None

def test_end_session():
    # Ensure session exists
    session_manager.start_session(8888)
    
    response = client.post("/session/end/8888")
    assert response.status_code == 200
    data = response.json()
    assert data["session_id"] == 8888
    assert "frame_count" in data
    
    # Verify it's deleted
    assert session_manager.get_session(8888) is None

def test_session_ttl_cleanup():
    session_manager.start_session(7777)
    session = session_manager.get_session(7777)
    
    # Simulate old session
    session.last_active_time = time.time() - 4000 # Older than 1 hour (3600s)
    
    deleted_count = session_manager.cleanup_old_sessions()
    assert deleted_count >= 1
    assert session_manager.get_session(7777) is None
