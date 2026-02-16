import { useState } from 'react';
import type { Task, Comment } from '@/types';
import { commentService } from '@/services/comments';
import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query';
import { Input } from '@/components/forms/Input';
import { Button } from '@/components/common/Button';

type Props = { task: Task };

export const TaskCard = ({ task }: Props) => {
  const queryClient = useQueryClient();
  const [newComment, setNewComment] = useState('');

  // Fetch comments
  const commentsQuery = useQuery({
    queryKey: ['comments', task.id],
    queryFn: () => commentService.list(task.id),
  });

  // Add comment mutation
  const addComment = useMutation({
    mutationFn: (content: string) => commentService.create(task.id, { content }),
    onSuccess: () => {
      setNewComment('');
      queryClient.invalidateQueries({ queryKey: ['comments', task.id] });
    },
  });

  // Delete comment mutation
  const deleteComment = useMutation({
    mutationFn: (commentId: number) => commentService.remove(commentId),
    onSuccess: () => queryClient.invalidateQueries({ queryKey: ['comments', task.id] }),
  });

  return (
    <div className="p-4 rounded-xl border border-slate-700 bg-slate-800">
      <h4 className="font-semibold text-white">{task.title}</h4>
      <p className="text-sm text-slate-300">{task.description}</p>

      {/* Comments */}
      <div className="mt-3 space-y-2">
        <h5 className="text-xs text-slate-400">Comments:</h5>
        {commentsQuery.data?.map((c: Comment) => (
          <div key={c.id} className="flex justify-between text-sm text-slate-200">
            <span>{c.content}</span>
            <button
              className="text-red-500 text-xs"
              onClick={() => deleteComment.mutate(c.id)}
            >
              Delete
            </button>
          </div>
        ))}

        <div className="flex gap-2 mt-2">
          <Input
            placeholder="Add comment..."
            value={newComment}
            onChange={(e) => setNewComment(e.target.value)}
          />
          <Button
            onClick={() => addComment.mutate(newComment)}
            disabled={!newComment.trim()}
          >
            Add
          </Button>
        </div>
      </div>
    </div>
  );
};
