'use client';

import { useState } from 'react';
import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query';
import { commentService, CreateCommentPayload, UpdateCommentPayload } from '@/services/comments';
import type { Comment } from '@/types';
import { Button } from '@/components/common/Button';
import { Input } from '@/components/forms/Input';
import { toast } from 'sonner';

type Props = {
  taskId: number;
};

export const CommentsPanel = ({ taskId }: Props) => {
  const queryClient = useQueryClient();
  const [newComment, setNewComment] = useState('');
  const [editingCommentId, setEditingCommentId] = useState<number | null>(null);
  const [editingContent, setEditingContent] = useState('');

  // Fetch comments
  const { data: comments = [], isLoading, isError, refetch } = useQuery({
    queryKey: ['comments', taskId],
    queryFn: () => commentService.list(taskId),
  });

  // Add comment
  const addMutation = useMutation({
    mutationFn: (payload: CreateCommentPayload) => commentService.create(taskId, payload),
    onSuccess: () => {
      toast.success('Comment added');
      setNewComment('');
      queryClient.invalidateQueries({ queryKey: ['comments', taskId] });
    },
    onError: (error: Error) => toast.error(error.message),
  });

  // Update comment
  const updateMutation = useMutation({
    mutationFn: ({ commentId, payload }: { commentId: number; payload: UpdateCommentPayload }) =>
      commentService.update(commentId, payload),
    onSuccess: () => {
      toast.success('Comment updated');
      setEditingCommentId(null);
      queryClient.invalidateQueries({ queryKey: ['comments', taskId] });
    },
    onError: (error: Error) => toast.error(error.message),
  });

  // Delete comment
  const deleteMutation = useMutation({
    mutationFn: (commentId: number) => commentService.remove(commentId),
    onSuccess: () => {
      toast.success('Comment deleted');
      queryClient.invalidateQueries({ queryKey: ['comments', taskId] });
    },
    onError: (error: Error) => toast.error(error.message),
  });

  const handleAdd = () => {
    if (!newComment.trim()) return;
    addMutation.mutate({ content: newComment });
  };

  const handleUpdate = (commentId: number) => {
    if (!editingContent.trim()) return;
    updateMutation.mutate({ commentId, payload: { content: editingContent } });
  };

  if (isLoading) return <p className="text-sm text-slate-500">Loading comments...</p>;
  if (isError) return <p className="text-sm text-red-500">Failed to load comments. <button onClick={() => refetch()}>Retry</button></p>;

  return (
    <div className="space-y-4">
      <h3 className="text-lg font-semibold text-white">Comments</h3>

      <div className="space-y-2">
        {comments.map((comment: Comment) => (
          <div key={comment.id} className="flex items-start justify-between gap-2 rounded-xl border border-slate-800 bg-slate-900/50 p-3">
            {editingCommentId === comment.id ? (
              <div className="flex-1 space-y-2">
                <Input
                  value={editingContent}
                  onChange={(e) => setEditingContent(e.target.value)}
                />
                <div className="flex gap-2">
                  <Button size="sm" onClick={() => handleUpdate(comment.id)}>Save</Button>
                  <Button size="sm" variant="secondary" onClick={() => setEditingCommentId(null)}>Cancel</Button>
                </div>
              </div>
            ) : (
              <>
                <p className="text-sm text-slate-300 flex-1">{comment.content}</p>
                <div className="flex gap-2">
                  <Button size="sm" variant="secondary" onClick={() => { setEditingCommentId(comment.id); setEditingContent(comment.content); }}>
                    Edit
                  </Button>
                  <Button size="sm" variant="danger" onClick={() => deleteMutation.mutate(comment.id)}>
                    Delete
                  </Button>
                </div>
              </>
            )}
          </div>
        ))}
      </div>

      <div className="flex gap-2">
        <Input
          placeholder="Add a comment..."
           className="flex-1 min-w-0"
          value={newComment}
          onChange={(e) => setNewComment(e.target.value)}
        />
        <Button onClick={handleAdd} loading={addMutation.isPending}>Add</Button>
      </div>
    </div>
  );
};
