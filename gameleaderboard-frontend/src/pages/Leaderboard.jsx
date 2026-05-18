import { useState, useEffect, useRef } from 'react';
import { useParams, Link } from 'react-router-dom';
import * as signalR from '@microsoft/signalr';
import { getLeaderboard } from '../services/api';

function Leaderboard() {
    const { levelId } = useParams();
    const [leaderboard, setLeaderboard] = useState(null);
    const [sortBy, setSortBy] = useState('time');
    const [loading, setLoading] = useState(true);
    const connectionRef = useRef(null);

    const fetchLeaderboard = async (sort) => {
        setLoading(true);
        try {
            const response = await getLeaderboard(levelId, sort);
            setLeaderboard(response.data);
        } catch (_) {
            console.error('Failed to fetch leaderboard');
        } finally {
            setLoading(false);
        }
    };

    // Set up SignalR connection
    useEffect(() => {
    const load = async () => {
        setLoading(true);
        try {
            const response = await getLeaderboard(levelId, sortBy);
            setLeaderboard(response.data);
        } catch (_) {
            console.error('Failed to fetch leaderboard');
        } finally {
            setLoading(false);
        }
    };
    load();
}, [levelId, sortBy]);

    // Fetch leaderboard when sort changes
    useEffect(() => {
        fetchLeaderboard(sortBy);
    }, [levelId, sortBy]);

    const formatTime = (seconds) => {
    const h  = Math.floor(seconds / 3600);
    const m  = Math.floor((seconds % 3600) / 60);
    const s  = Math.floor(seconds % 60);
    const ms = Math.floor((seconds * 1000) % 1000);

    if (h > 0)
        return `${String(h).padStart(2, '0')}:${String(m).padStart(2, '0')}:${String(s).padStart(2, '0')}:${String(ms).padStart(3, '0')}`;

    return `${String(m).padStart(2, '0')}:${String(s).padStart(2, '0')}:${String(ms).padStart(3, '0')}`;
};

    if (loading) return <div className="loading">Loading leaderboard...</div>;

    return (
        <div className="leaderboard-page">
            <h1>🏆 {leaderboard?.levelName}</h1>

            <div className="sort-buttons">
                <span>Sort by: </span>
                {['time', 'score', 'deaths'].map(option => (
                    <button
                        key={option}
                        className={sortBy === option ? 'active' : ''}
                        onClick={() => setSortBy(option)}
                    >
                        {option.charAt(0).toUpperCase() + option.slice(1)}
                    </button>
                ))}
            </div>

            {leaderboard?.entries?.length === 0 ? (
                <p>No runs yet — be the first!</p>
            ) : (
                <table className="leaderboard-table">
                    <thead>
                        <tr>
                            <th>#</th>
                            <th>Player</th>
                            <th>Time</th>
                            <th>Deaths</th>
                            <th>Score</th>
                            <th>Date</th>
                        </tr>
                    </thead>
                    <tbody>
                        {leaderboard?.entries?.map((entry, index) => (
                            <tr key={entry.playerId}>
                                <td>{index + 1}</td>
                                <td>
                                    <Link to={`/profile/${entry.playerId}`}>
                                        {entry.username}
                                    </Link>
                                </td>
                                <td>{formatTime(entry.timeSeconds)}</td>
                                <td>{entry.deaths}</td>
                                <td>{entry.score}</td>
                                <td>{new Date(entry.submittedAt).toLocaleDateString()}</td>
                            </tr>
                        ))}
                    </tbody>
                </table>
            )}

            <Link to="/" className="back-link">← Back to Home</Link>
        </div>
    );
}

export default Leaderboard;