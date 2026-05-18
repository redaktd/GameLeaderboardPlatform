import { useState, useEffect } from 'react';
import { Link } from 'react-router-dom';
import { getLeaderboard, getLevels } from '../services/api';

function Home() {
    const [levels, setLevels] = useState([]);
    const [previews, setPreviews] = useState({});

    // Fetch levels from API
    useEffect(() => {
        const fetchLevels = async () => {
            try {
                const response = await getLevels();
                setLevels(response.data);
            } catch (_) {
                console.error('Failed to fetch levels');
            }
        };
        fetchLevels();
    }, []);

    // Fetch previews when levels are loaded
    useEffect(() => {
        if (levels.length === 0) return;
        levels.forEach(async (level) => {
            try {
                const response = await getLeaderboard(level.id, 'time', 1, 3);
                setPreviews(prev => ({ ...prev, [level.id]: response.data }));
            } catch (_) {
                console.error(`Failed to load preview for level ${level.id}`);
            }
        });
    }, [levels]);

    const formatTime = (seconds) => {
        const h  = Math.floor(seconds / 3600);
        const m  = Math.floor((seconds % 3600) / 60);
        const s  = Math.floor(seconds % 60);
        const ms = Math.floor((seconds * 1000) % 1000);

        if (h > 0)
            return `${String(h).padStart(2, '0')}:${String(m).padStart(2, '0')}:${String(s).padStart(2, '0')}:${String(ms).padStart(3, '0')}`;

        return `${String(m).padStart(2, '0')}:${String(s).padStart(2, '00')}:${String(ms).padStart(3, '0')}`;
    };

    return (
        <div className="home">
            <h1>🏆 Leaderboards</h1>
            <p>Select a level to view the full leaderboard</p>
            <div className="levels-grid">
                {levels.map(level => (
                    <div key={level.id} className="level-card">
                        <h2>{level.name}</h2>
                        {previews[level.id] && previews[level.id].entries.length > 0 ? (
                            <table className="preview-table">
                                <thead>
                                    <tr>
                                        <th>#</th>
                                        <th>Player</th>
                                        <th>Time</th>
                                        <th>Score</th>
                                    </tr>
                                </thead>
                                <tbody>
                                    {previews[level.id].entries.map((entry, index) => (
                                        <tr key={entry.playerId}>
                                            <td>{index + 1}</td>
                                            <td>
                                                <Link to={`/profile/${entry.playerId}`}>
                                                    {entry.username}
                                                </Link>
                                            </td>
                                            <td>{formatTime(entry.timeSeconds)}</td>
                                            <td>{entry.score}</td>
                                        </tr>
                                    ))}
                                </tbody>
                            </table>
                        ) : (
                            <p className="no-entries">No runs yet — be the first!</p>
                        )}
                        <Link to={`/leaderboard/${level.id}`} className="view-full">
                            View Full Leaderboard →
                        </Link>
                    </div>
                ))}
            </div>
        </div>
    );
}

export default Home;